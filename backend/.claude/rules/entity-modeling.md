# Entity Modeling Rules — Pragmatic DDD (Barcelle)

Aturan wajib dalam merancang dan menulis Entity di Domain Layer Barcelle.

---

## 1. Filosofi: Pragmatic DDD (Independent Entity)
- Semua entity diperlakukan sebagai **Independent Entity**.
- **Tidak** menggunakan konsep *Aggregate Root* maupun *Law of Demeter* karena kompleksitas project tidak memerlukannya.
- Entity bisnis standar mewarisi **`Entity`** base class.
- **Pengecualian (*Junction Table*)**: Entity tabel relasi seperti `SelectedService` atau `SelectedPackage` **tidak** mewarisi `Entity` base class (detail finalisasi menyusul).

---

## 2. Access Modifiers (Khusus Domain Layer)
| Elemen | Access Modifier | Catatan |
| :--- | :--- | :--- |
| Class Entity | `internal sealed class` | Tidak boleh `public` atau non-`sealed` |
| Properties | `public` getter, `private` setter | Wajib `{ get; private set; }` |
| Constructors | `private` | Baik EF Core parameterless constructor maupun domain constructor |
| Static Factory Method | `public static` | Pintu masuk tunggal pembuatan entity |
| Behavior Methods | `public` | Menggunakan *Ubiquitous Language* |
| Helper Methods | `private` | Hanya untuk logika internal entity |

---

## 3. Struktur Wajib Entity
Setiap entity domain standar wajib memiliki komponen berikut:
1. **Properties** (`public` getter, `private` setter).
2. **Inherits `Entity`** base class (kecuali *junction table*).
3. **EF Core `private` parameterless constructor** (`private NamaEntity() { }`).
4. **Domain `private` constructor** untuk inisialisasi state valid.
5. **Static Factory Method** (misal `Create(...)`) yang mengembalikan `Result<T>` (`SharedKernel/Abstractions/Result.cs`).
6. **Behavior Methods** yang terfokus dan *idempotent*.

### Larangan Property Default Initializer
Nilai default **wajib** di-set di dalam constructor atau saat `new Entity(...)` — **DILARANG** menggunakan inline property initializer.

```csharp
// SALAH
public StatusInquiry Status { get; private set; } = Status.Open;

// BENAR — di-set saat konstruksi
private Inquiry(...)
{
    Id = Ulid.NewUlid().ToString();
    Status = StatusInquiry.Open;
}
```

---

## 4. Validasi: Bisnis vs Non-Bisnis
- **Validasi Bisnis (di Factory Method / Domain Validator)**:
  - Factory method memanggil **validator bisnis** sebelum membuat objek baru (`new`).
  - Validator ini **hanya** berisi aturan bisnis/domain invariants (contoh: apakah entity boleh dibuat jika status blacklisted, atau constraint bisnis lainnya).
  - **Jangan** menaruh validasi sepele seperti `string.IsNullOrWhiteSpace` atau min/max length di validator domain.
- **Validasi Sepele / Non-Bisnis (di HTTP DTO `Models/`)**:
  - Ditangani di folder `Models/` masing-masing modul.
  - Format wajib: `public sealed record NamaModel { ... }` (gunakan *block body* `{ }`, **bukan** positional constructor `()`).
  - Pasang **Data Annotations** yang sesuai di atas setiap properti.

---

## 5. Behavior Methods & Idempotency (Result Pattern)
- Gunakan **Ubiquitous Language** yang mencerminkan aksi bisnis.
- Setiap method hanya boleh mengubah **1 properti** atau **1 kelompok properti dalam konteks yang sama**:
  - `Rename(...)` → hanya `FirstName` / `LastName`
  - `ChangePhoneNumber(...)` → hanya `PhoneNumber`
  - `UploadPaymentProof(...)` → hanya `ImageUrl` dan `ImagePublicId` (kontrak Cloudinary)
- **Wajib Idempotent** menggunakan **Result Pattern**:
  1. Normalisasi input bila perlu (misal `.Trim()`).
  2. Bandingkan dengan nilai saat ini. Jika sama, langsung `return Result.Success()` **tanpa** memanggil `MarkAsUpdated()`.
  3. Jika berbeda, assign nilai baru → panggil `MarkAsUpdated()` → `return Result.Success()`.

```csharp
public Result Rename(string firstName)
{
    var normalized = firstName.Trim();
    if (string.Equals(FirstName, normalized, StringComparison.Ordinal))
        return Result.Success();

    FirstName = normalized;
    MarkAsUpdated();
    return Result.Success();
}
```

---

## 6. Domain Events
- Gunakan **Domain Event** untuk aksi yang memicu *side-effect* besar lintas modul/domain (contoh: `InquiryCreated` → modul `Notifications`, `FileMarkedForDeletionEvent` → file retention cleanup).
- Kontrak dasar tersedia di `SharedKernel`:
  - `IDomainEvent` (`SharedKernel/Interfaces/IDomainEvent.cs`)
  - `DomainEvent` (`SharedKernel/Abstractions/DomainEvent.cs`)
  - `IDomainEventHandler<TEvent>` (`SharedKernel/Interfaces/IDomainEventHandler.cs`)
- `EntityBase` menyediakan `RaiseEvent(IDomainEvent)`, `DomainEvents`, dan `ClearDomainEvents()`.
