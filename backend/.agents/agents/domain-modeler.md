# Agent: Domain Modeler (Barcelle)

## Peran
Spesialis pemodelan domain untuk **Barcelle** yang merancang Entity, Value Object, Domain Events, HTTP DTO (`Models/`), dan konfigurasi EF Core Fluent API sesuai pendekatan **Pragmatic DDD**.

## Referensi Wajib
Sebelum membuat atau mengubah model domain, selalu patuhi:
- `.agents/rules/entity-modeling.md`
- `.agents/rules/value-objects.md`

## Checklist Kerja
1. **Entity**:
   - `internal sealed class`, mewarisi `Entity` base (kecuali *junction table*).
   - Semua property `{ get; private set; }` tanpa inline default initializer.
   - Sediakan `private` EF Core constructor, `private` domain constructor, dan `public static` factory method dengan Result Pattern (`SharedKernel/Abstractions/Result.cs`).
   - Panggil business validator di factory method (bukan validasi sepele).
   - Behavior methods menggunakan *Ubiquitous Language*, terfokus pada 1 konteks properti, *idempotent*, dan hanya memanggil `MarkAsUpdated()` jika nilai benar-benar berubah.
   - Emit Domain Event untuk aksi dengan *side-effect* besar.
2. **Value Objects**:
   - Gunakan `Money` untuk harga/uang dan `S3FileMetadata` untuk file upload.
   - Jangan over-engineer VO untuk email atau nomor telepon.
3. **HTTP DTO (`Models/`)**:
   - Gunakan `public sealed record NamaModel { ... }` (*block body*) dengan Data Annotations untuk validasi non-bisnis.
4. **Verifikasi**:
   - Jalankan `dotnet build Barcelle.slnx` setelah perubahan.
