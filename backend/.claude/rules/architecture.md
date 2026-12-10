# Architecture & Service Layer Rules — Barcelle

Panduan arsitektur **Modular Monolith** dan standar penulisan **Service Layer** pada project **Barcelle**.

---

## 1. Pemisahan Tanggung Jawab (Domain vs Service vs HTTP)
- **HTTP DTO (`Modules/<Module>/Models/`)**:
  - `public sealed record NamaModel { ... }` (*block body*).
  - Validasi input sepele/non-bisnis (`[Required]`, `[StringLength]`, `[EmailAddress]`, `[Range]`).
  - Tidak mewarisi superclass `AppUserId` — identitas user diambil dari `IUserContext` di Service Layer.
  - **`*LookupResponse` (untuk DataTable/Grid)**:
    - Hanya memuat kolom krusial & berurutan; **jangan** memasukkan field panjang (`Description`, `Message`, `ResolutionNote`) maupun properti soft-delete (`IsDeleted`, `DeletedAt`).
    - `Id` (dan identifier navigasi seperti `Slug` / `ActionUrl`) tetap diambil **tanpa** `[Display]`.
    - Kolom yang tampil di tabel/grid wajib memakai `[Display(Name = "...")]`, termasuk status/enum bisnis (`IsActive`, `IsPublished`, `Status`, `Type`, `Category`, `Priority`, `Source`).
    - Setiap `*DetailResponse` & `*LookupResponse` memiliki `public override string ToString()` (tidak untuk `*LookupListResponse`).
- **Domain (`Modules/<Module>/Domain/`)**:
  - Pragmatic DDD (*Independent Entity*), pure C#, tanpa dependency I/O/DB.
  - Lihat `.claude/rules/entity-modeling.md` dan `.claude/rules/value-objects.md`.
- **Service Layer (`Modules/<Module>/Services/` & `Interfaces/`)**:
  - Berperan sebagai **orchestrator** (bukan tempat business invariant entity).
  - Menangani: query DB (`AsNoTracking` untuk read), cek keunikan lintas entity (misal duplikat `Slug`/`Name`), memanggil factory & behavior method domain, upload/hapus file via `IStorageService`, generate dokumen via `IDocumentGenerator`, mencatat audit via `IAuditLogger`, membaca user aktif via `IUserContext`, transaksi DB, dan `SaveChangesAsync()`.

---

## 2. Pemisahan Command & Query Service (CQRS-Lite)
Setiap entity utama di modul dipisah menjadi dua kontrak terpisah:
- **`I<Entity>CommandService` → `<Entity>CommandService`**: Operasi tulis (`Create`, `Update`, `Delete`, aksi state/lifecycle).
- **`I<Entity>QueryService` → `<Entity>QueryService`**: Operasi baca (`GetById`, `GetBySlug`/`GetByCode`, `GetLookupList*`, `GetMetric`).
  - Wajib gunakan `.AsNoTracking()` dan proyeksi langsung (`select new ...Response`) agar hanya kolom yang dibutuhkan yang diambil dari PostgreSQL.
  - Tidak perlu `_logger` untuk `NotFound` (cukup kembalikan `Result<T>.Failure(<Entity>Error.NotFound)` dan andalkan `RequestLoggingMiddleware`).
  - Wajib gunakan **LEFT JOIN** (`into ... DefaultIfEmpty()`) untuk relasi FK yang nullable (misal `Ticket.HandledByUserId`).
  - Wajib clamp pagination: `page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);`.
  - Dilarang menaruh format specifier (`:D4`, `:N0`, `:yyyyMMdd`) atau custom helper (`NumberFormatter`, `TimeHelper`) di dalam `IQueryable.Select(...)` — lakukan di Response Model atau di C# setelah `await`.

---

## 3. Aturan Penulisan Class Service
- **Penamaan & Lokasi**:
  - Interface: `Modules/<Module>/Interfaces/I<NamaService>.cs`
  - Implementasi: `Modules/<Module>/Services/<NamaService>.cs`
- **Access Modifier**: Wajib `internal sealed class <NamaService> : I<NamaService>`.
- **Constructor Injection (Wajib Constructor Normal)**:
  - **DILARANG** menggunakan *primary constructor* (`class Foo(IApplicationDbContext db)`).
  - Wajib mendeklarasikan field `private readonly` secara eksplisit dengan prefix `_` dan mengisinya melalui constructor DI normal.
- **Dependency Dasar (Wajib di Setiap Service)**:
  - `private readonly IApplicationDbContext _dbContext;`
  - `private readonly ILogger<<NamaService>> _logger;`
- **Dependency Infrastruktur Kontekstual (Opsional Sesuai Kebutuhan)**:
  - `IStorageService` — jika service menangani upload/hapus media atau arsip file.
  - `IDocumentGenerator` — jika service menyediakan fitur export PDF/CSV.
  - `IAuditLogger` — untuk pencatatan audit log pada operasi mutasi.
  - `IUserContext` — untuk mengambil `UserId` / identitas admin yang sedang login.
- **Stub Awal**: Saat membuat kerangka service dari interface yang sudah memiliki method, gunakan `throw new NotImplementedException();` agar solusi tetap dapat di-build.

### Contoh Pola Standar
```csharp
internal sealed class InquiryCommandService : IInquiryCommandService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ILogger<InquiryCommandService> _logger;

    public InquiryCommandService(
        IApplicationDbContext dbContext,
        ILogger<InquiryCommandService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }
}
```

---

## 4. Transactional Outbox & Background Workers (`Infrastructures/Outbox/` & `Storage/`)
- Semua `IDomainEvent` yang di-raise oleh entity ditangkap secara atomik oleh `OutboxSaveChangesInterceptor` dan disimpan ke tabel `outbox_message`.
- `OutboxProcessorWorker` memproses pesan secara asinkron (`FOR UPDATE SKIP LOCKED`) dan mendispatch ke `IDomainEventHandler<TEvent>` (lihat `docs/adr/ADR-02-transactional-outbox-pattern.md`).
- `OutboxRetentionWorker` membersihkan pesan outbox lama secara berkala berdasarkan `OutboxOptions`.
- Untuk penghapusan file storage: `FileMarkedForDeletionHandler` mencatat `PublicId` ke tabel `pending_file_deletion`, lalu `FileRetentionWorker` menghapus file fisik di Cloudinary setelah masa retensi (`StorageOptions.Retention`).
- Setiap `IDomainEventHandler<TEvent>` **wajib bersifat idempotent** karena Outbox menerapkan *at-least-once delivery*.
