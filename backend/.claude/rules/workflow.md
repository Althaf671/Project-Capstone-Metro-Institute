# Workflow Terarah — Panduan Pengembangan

Panduan standar untuk membangun fitur **Workflow Terarah** (Diagram Alur + Wizard Aksi) pada modul Barcelle.

---

## 1. Kapan Modul Membutuhkan Workflow?
- **Wajib / Cocok untuk proses bisnis kompleks** dengan transisi status bertahap dan aturan state machine (contoh: **Inquiries / Pesanan**, **Ticketing / Tiket Bantuan**).
- **Dilarang untuk modul CMS** yang sifatnya CRUD katalog/konten (contoh: **Portfolios**, **StudioServices**, **StudioPackages**).

---

## 2. Manajemen State (Multi-Machine & Multi-Admin)
- **Single Source of Truth = Database** — Jangan pernah menyimpan state workflow di `localStorage` atau session browser agar 1 akun yang login di banyak device (atau beberapa admin) selalu melihat posisi yang identik.
- **Derived State**:
  - Posisi node aktif di Diagram Alur dan Tab aktif di Wizard diturunkan langsung dari `Status` entitas di PostgreSQL.
  - Checklist di dalam Wizard diturunkan dari data nyata di DB (mis. `Archives.TotalCount > 0`, `!string.IsNullOrWhiteSpace(InquiryId)`, `!string.IsNullOrWhiteSpace(ResolutionNote)`, semua arsip `IsLocked`).
  - Hanya jika ada checklist manual yang tidak memiliki representasi kolom di DB, simpan sebagai kolom `jsonb` ringan di DB.
- **Konflik & Keamanan Transisi**:
  - Seluruh aturan transisi status & idempotensi wajib dijaga di **Domain Entity** (mis. `EnsureTicketIsEditable`, `ChangeStatus`, `ApplyResolutionNote`, `Close`), bukan di UI atau tersebar di CommandService.

---

## 3. Struktur UI & UX (Khusus Admin Non-Teknis)
- **Top Action Bar**:
  - Kiri: Tombol `Kembali` menuju halaman detail item (pertahankan format route seperti `TKT-yyyyMMdd-NNNN`).
  - Kanan: Badge kode item + tombol **`Panduan`** (icon `info`, sejajar tinggi via `align-items-stretch`) yang membuka modal panduan singkat 4 tahap workflow.
- **Layout 2 Kolom**:
  - **Kiri (`col-12 col-xl-5`, ~42%) — Diagram Alur**: Node vertikal yang dapat di-expand/collapse (`collapse`) untuk melihat ringkasan tiap tahap, dengan indikator jelas (*Aktif*, *Selesai*, *Berikutnya*, *Akhir*).
  - **Kanan (`col-12 col-xl-7`, ~58%) — Wizard Aksi Multi-Tab (`.nav-pills`)**: 1 tab per status bisnis, hanya menampilkan informasi dan aksi yang relevan pada tahap tersebut.
- **Detail Wajib**:
  - Semua kotak konten bagian dalam menggunakan `rounded-3`.
  - Sertakan peringatan verifikasi sebelum transisi penting (mis. cek data pelanggan di tahap `Open`, dan pengingat kembali ke halaman Detail jika ada info yang perlu diperbaiki sebelum `Closed`).
  - Pada tahap `In Progress`, sediakan shortcut kontak cepat (**Chat WhatsApp** & **Kirim Email**) serta **Unggah Arsip**.
- **Tombol Aksi di Tabel Utama**:
  - Sediakan tombol primary hijau **`Proses`** (`arrow-right-circle`) di samping `Detail` agar admin bisa langsung masuk ke halaman workflow.
