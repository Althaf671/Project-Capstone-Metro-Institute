# Testing Rules — Barcelle

Standar pengujian otomatis dan dokumentasi skenario untuk **Barcelle**.

---

## 1. Framework & Assertion
- **Test Framework**: **xUnit** (`test/test.csproj`).
- **Assertion**: Gunakan **`Assert.*` bawaan xUnit** saja (tanpa library assertion pihak ketiga seperti FluentAssertions/Shouldly).
- **Visibility**: Karena domain entity dan value object menggunakan `internal sealed class`, `src/Web/Barcelle.csproj` menyediakan `<InternalsVisibleTo Include="test" />`.

---

## 2. Pattern Wajib: AAA (Arrange–Act–Assert)
Setiap method test wajib mengikuti struktur **Arrange–Act–Assert** dengan pemisahan blok yang jelas:

```csharp
[Fact]
public void Should_ReturnFailure_When_DisplayOrderIsZero()
{
    // Arrange
    var image = CreateValidFileMetadata();

    // Act
    var result = PortfolioItem.Create("Wedding", "wedding", "Desc", image, 0, "cat-1");

    // Assert
    Assert.True(result.IsFailure);
    Assert.Equal(PortfolioItemError.DisplayOrderShouldAboveZero, result.Error);
}
```

---

## 3. Naming Convention
- **Nama Class Test**: `<TargetClass>Tests` (contoh: `PortfolioCategoryTests`, `PortfolioItemTests`, `MoneyTests`).
- **Nama Method Test**: **`Should_ExpectedResult_When_Scenario`**
  - Contoh:
    - `Should_CreateCategory_When_InputIsValid`
    - `Should_NotUpdateTimestamp_When_RenameWithSameValue`
    - `Should_RaiseFileMarkedForDeletionEvent_When_CoverImageChanged`
    - `Should_ReturnFailure_When_DisplayOrderIsZero`

---

## 4. Struktur Folder (Per Jenis + Mirror `src/Web/`)
```text
test/
├── Unit/
│   ├── SharedKernel/
│   │   └── ValueObjects/
│   │       ├── MoneyTests.cs
│   │       └── FileMetadataTests.cs
│   └── Modules/
│       └── Portfolios/
│           └── Domain/
│               ├── PortfolioCategoryTests.cs
│               └── PortfolioItemTests.cs
└── Integration/
    └── Modules/
        └── ...
```

---

## 5. Cakupan & Dokumentasi Test (`docs/test/`)
- **Domain Unit Test (`docs/test/module/<module>/domain/*.md`)**:
  - Format tabel Markdown (`ID`, `Method`, `Test Name`, `Kondisi / Input`, `Expected Result`).
  - Wajib menguji setiap entity & value object satu per satu:
    1. **Happy Path** (pembuatan, perubahan state, nilai default).
    2. **Sad Path / Validasi Bisnis** (memastikan `Result.IsFailure` & `Error` yang tepat).
    3. **Normalisasi** (`.Trim()`, `.ToSlug()`, `.ToPascalCaseWithSpaces()`).
    4. **Idempotency** (memastikan `UpdatedAt` tetap `null`/tidak berubah dan tidak memicu double-event saat nilai sama atau sudah di state target).
    5. **Domain Events** (memastikan event yang tepat di-raise pada `DomainEvents` dengan payload yang benar).
- **Service Scenario (`docs/test/scenario/`)**:
  - Format tabel Markdown khusus alur orkestrasi **Service Layer** (interaksi DB, keunikan data, storage, transaksi, audit log).
