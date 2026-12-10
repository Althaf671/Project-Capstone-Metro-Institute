# Value Objects Rules — Pragmatic DDD (Barcelle)

Penggunaan Value Object di Barcelle bersifat **pragmatis** — hanya dibuat untuk konsep domain yang benar-benar memiliki struktur atau aturan nilai yang jelas, bukan membungkus semua tipe primitif secara berlebihan.

---

## 1. Value Object yang Digunakan
- **`Money` (`Money.cs`)**: Wajib dipakai untuk membungkus semua properti harga atau nilai yang melibatkan uang.
- **`S3FileMetadata` (`S3FileMetadata.cs`)** *(planned)*: Membungkus properti metadata file upload.

---

## 2. Yang TIDAK Menggunakan Value Object
- **Nomor Telepon**: Tidak dibuatkan Value Object — gunakan *extension method* untuk normalisasi/formatting.
- **Email**: Tidak perlu Value Object — cukup tipe `string` dengan Data Annotation di HTTP DTO (`Models/`).
- **Primitive sederhana lainnya**: Validasi format/panjang/null ditangani oleh Data Annotations di `Models/` (`public sealed record NamaModel { ... }`).

---

## 3. Prinsip Desain Value Object
- Immutable (tidak bisa diubah setelah dibuat; perubahan berarti membuat instance baru).
- Equality berdasarkan nilai (*value equality*).
- Gunakan Result Pattern bila pembuatan Value Object bisa gagal karena aturan domain.
