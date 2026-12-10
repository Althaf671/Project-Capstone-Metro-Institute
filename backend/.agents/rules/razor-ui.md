# Razor Pages & UI Rules

> Mencakup aturan **Dynamic RBAC**, **Admin Layout**, **Identity/Login**, **Error Handling**, dan **CSRF/HTMX**. Aturan design system dikelola terpisah.

## 1. Dynamic RBAC & Protected Pages
- **Permission-Only di Modul**: Role modular (`InquiriesAdmin`, `BillingAdmin`, `StudioServicesAdmin`, `PortfoliosAdmin`, `TicketingAdmin`) hanya label jabatan & template default seeding — **dilarang** dipakai sebagai pagar akses (`[Authorize(Roles = ...)]` / `IsInRole(...)`) di halaman/UI modul. Satu-satunya pengecualian role-check: `AppPolicies.SuperAdminOnly` & bypass `SuperAdmin`.
- **Single Source of Truth**: Aturan cek permission berada di `ClaimsPrincipalExtensions.HasPermissions(...)` (`SuperAdmin` bypass + claim `"permission"`), dipanggil oleh `PermissionHandler` maupun `.cshtml`.
- **Proteksi 4 Lapis**:
  1. **Folder `/Admin`**: `options.Conventions.AuthorizeFolder("/Admin", AppPermissions.Dashboard.Read)` di `Extensions/ServiceCollectionExtensions.cs`.
  2. **Level Halaman (`PageModel`)**: `[Authorize(Policy = AppPermissions.<Modul>.ReadOverview)]` (overview/tabel), `ReadDetail` (detail), atau `AppPolicies.SuperAdminOnly` (manajemen admin/RBAC).
  3. **Level Handler (`OnPost...`)**: `[Authorize]` tidak berlaku di method handler Razor Pages — wajib cek eksplisit `if (!await HasPermissionAsync(AppPermissions.<Modul>.<Aksi>)) return Forbid();`.
  4. **Level UI (`.cshtml`)**: Sembunyikan/tampilkan menu & tombol secara dinamis memakai `User.HasPermissions(...)` / `User.IsSuperAdmin()`.

## 2. Base Class `DashboardPageModel`
- `Pages/Admin/DashboardPageModel.cs` adalah `public abstract class DashboardPageModel : PageModel`.
- Menyediakan field `protected` (`_userContext`, `_toast`, `_authorizationService`) dan helper `protected`: `HasPermissionAsync(string)`, `TryGetUserId(out string)`, `IsAjax`, `IsHtmx`, `AjaxErrors()`, `AddModelErrors(...)`, `KeepOnly(...)`.
- Gunakan `IUserContext` untuk identitas user/IP, dan `HttpContext`/`Request`/`Response` khusus untuk urusan HTTP/HTMX.

## 3. Dynamic UI Rendering (`_Sidebar.cshtml` & `_Breadcrumbs.cshtml`)
- Setiap `NavItem` (`SidebarViewModel.cs`) membawa `string? RequiredPermission`.
- Loop grup di `_Sidebar.cshtml` memfilter `NavItems` dengan `RequiredPermission is null || User.HasPermissions(RequiredPermission)`, dan **skip grup** jika `visibleItems.Count == 0` agar heading grup tidak tampil kosong.
- Base URL admin konsisten di `/admin/dashboard` (exact-match di `IsActive` untuk root `/admin/dashboard`, serta `isHome` di `_Breadcrumbs.cshtml`).

## 4. Identity, Login & Dev Quick Fill
- `Login.cshtml` menggunakan `asp-page-handler="Login"` dan wajib menyertakan `asp-route-returnUrl="@Model.ReturnUrl"`.
- `EntityConstant.MaxPasswordLength = 128` (jangan terlalu pendek karena `asp-for` otomatis merender `maxlength`).
- **Post-Login Role Redirect**: Jika `ReturnUrl` kosong setelah `LoginAsync`, lakukan `RedirectToPage()` ke `OnGet` agar cookie auth terbaca ke `HttpContext.User` sebelum `GetDefaultRedirectByRole()` mengecek `IsAdmin()`.
- **Dev Quick Fill**: Dropdown Bootstrap 5 di `Login.cshtml` hanya dirender saat `IsDevelopment()`, membaca 5 akun admin modular dari `AdminCredentialsOptions` via `IConfiguration` (**jangan pernah hardcode kredensial**), dan **mengecualikan `SuperAdmin`**.

## 5. Layout Admin, Error Handling, CSRF & HTMX
- **Admin Layout (`Pages/Admin/_Layout.cshtml`)**:
  - Viewport dikunci `100vh`/`100dvh` (`overflow: hidden`) via `html:has(.dashboard-shell), body:has(.dashboard-shell)` di `_dashboard-shell.scss`; hanya `#page-body` dan sidebar `<nav>` yang scrollable.
  - Set `ViewData["NotyfInMain"] = true` (dicek di `Shared/_Layout.cshtml` agar Notyf tidak dobel) dan forward `@section Head`.
  - `Shared/_Layout.cshtml` memuat `~/css/app.css`, `~/Barcelle.styles.css`, dan `bootstrap.bundle.min.js`.
- **Error Handling (`ApplicationBuilderExtensions.cs`)**: `UseDeveloperExceptionPage()` di Development; `UseExceptionHandler("/Error")` (custom `Pages/Error.cshtml`) + `UseHsts()` di Production.
- **CSRF & HTMX**:
  - `Shared/_Layout.cshtml` merender `<meta name="csrf-token" ...>` dan `wwwroot/js/site.js` melampirkan header `X-CSRF-TOKEN` otomatis pada semua request HTMX non-`GET` (`htmx:configRequest`).
  - Cookie events di `Infrastructures/Identity/ServiceCollectionExtensions.cs` mengirim header `HX-Redirect` + status `401`/`403` untuk request HTMX (`HX-Request: true`).

## 6. Struktur Halaman & PageModel per Modul (`/Admin/<Modul>`)
- **Struktur Folder**:
  - `<Modul>PageModel.cs` (`: DashboardPageModel`) — memegang `I...QueryService` & `I...CommandService` modul.
  - `Index.cshtml` / `.cshtml.cs` (Overview: Metrics, DataTable, FormDrawer Create) & `Detail.cshtml` / `.cshtml.cs` (Detail + FormDrawer Edit/Aksi).
  - `Partials/_Create<Entity>Form.cshtml` & `Partials/_Edit<Entity>Form.cshtml` — pisahkan form dari halaman utama (hindari `Func<object?, IHtmlContent>` panjang di `@{ ... }`).
- **Urutan Baku `PageModel` (Atas → Bawah)**:
  1. `[Authorize(Policy = AppPermissions.<Modul>.ReadOverview / ReadDetail)]` + `[EnableRateLimiting(...)]`.
  2. `private readonly` fields (service tambahan).
  3. `[BindProperty]` request DTO (`CreateRequest`, `EditRequest`, dll.).
  4. `public` view/model properties (`TableItems`, `MetricItem`, `...Options`, `Detail`, dll.).
  5. Constructor (`: base(...)`).
  6. `OnGetAsync(CancellationToken ct)`: tanpa `TryGetUserId` (kecuali butuh `appUserId`), tampilkan `TempData["ToastSuccess"]`, lalu `await LoadPageDataAsync(ct)` → `return Page()`.
  7. `OnPost...Async(CancellationToken ct)`:
     - Cek RBAC di baris pertama: `if (!await HasPermissionAsync(AppPermissions.<Modul>.<Aksi>)) return Forbid();`.
     - `KeepOnly(nameof(<RequestProp>))`.
     - `!ModelState.IsValid` → `if (IsAjax) return AjaxErrors();` → `await LoadPageDataAsync(ct); return Page();`.
     - Panggil command service → jika `IsFailure`: `AddModelErrors(res.Errors, nameof(<RequestProp>))` (field error ke `ModelState`, non-field via `_toast.ToastError`) → `if (IsAjax) return AjaxErrors();` → `await LoadPageDataAsync(ct); return Page();`.
     - Jika sukses: `TempData["ToastSuccess"] = "..."` → `if (IsAjax) return new JsonResult(new { redirect = Request.Path.Value });` → `return RedirectToPage();`.
  8. Private helpers `Load...Async` (jika `IsFailure` → `_toast.ToastError(...)` + **wajib `return;`**) dan `LoadPageDataAsync`.
- **Optimasi Query RBAC**: Di `LoadPageDataAsync`, bungkus loader khusus dropdown form Create/Edit dengan `if (User.HasPermissions(AppPermissions.<Modul>.Create))` agar tidak menjalankan query yang tidak dipakai.
- **View (`.cshtml`) & `_FormDrawer`**:
  - `_FormDrawer` memakai `BodyPartial` + `BodyModel` (fallback ke `Body` jika perlu), dan dibungkus `@if (User.HasPermissions(AppPermissions.<Modul>.Create / Edit))`.
  - `_DataTable` membangun `actions` (`Detail` → `ReadDetail`) dan `toolbar` (`Ekspor` → `Export`, `Buat ...` → `Create`) secara dinamis sesuai `User.HasPermissions(...)`.
  - **Dilarang** mengimpor CDN Lucide di `@section Scripts` halaman child (sudah lokal di `Shared/_Layout.cshtml` + auto-init di `site.js`).
 

---

## Standar Layout Header, Metric Card, & Komponen Admin

### 1. Topbar & Page Header
- **Topbar (`_Header.cshtml`)**: Breadcrumb selalu berada di sisi kiri topbar (`_Breadcrumbs.cshtml`); pencarian global (`Ctrl+K`) berbentuk tombol icon kaca pembesar di sisi kanan topbar. **Jangan** merender `_Breadcrumbs.cshtml` lagi di dalam konten halaman.
- **Halaman Overview**: Gunakan `<header class="d-flex align-items-center justify-content-between gap-3 flex-wrap pb-3 border-bottom">` dengan `h1` + pill jumlah data + 1 baris keterangan singkat di kiri, dan **1 tombol aksi utama** di kanan.
  - Untuk modul dengan entitas parent + child (seperti *StudioServices* dan *Portfolios*), gabungkan aksi tambah menjadi **1 tombol dropdown `Tambah`** (`plus` + `chevron-down`) dengan icon berbeda untuk tiap opsi.
- **Halaman Detail**: Gunakan tombol putih **Kembali** (`btn bg-white border shadow-sm d-inline-flex align-items-center gap-2 align-self-start` + icon `arrow-left`) di kiri menuju halaman overview modul, dan tombol **Hapus** / **Edit** di kanan.

### 2. Actionable Metric Cards (`_MetricCard.cshtml`)
- **User-Centric & Non-Pasif**: Ganti tren *"now vs yesterday"* dengan `Subtitle` berisi sinyal keputusan yang natural, singkat, dan tidak ambigu (contoh: *"X orang belum transfer > 3 hari"*, *"X pakai booking · Y langsung pesan"*, *"Semua kategori punya karya"*).
- **Hierarki Visual Terkendali**: Icon selalu netral (`var(--bs-secondary-color)`), aksen warna halus (`warning`, `info`, `success`) hanya diterapkan di teks `Subtitle`. Footer tirai **Lihat detail** (`bg: var(--bs-tertiary-bg)`) diredam saat diam dan menyala ke `var(--bs-primary)` saat hover.
- **Tinggi Sejajar**: Kolom grid metric wajib menggunakan `d-flex` dan card menggunakan `h-100`.
- **1-Click Filter**: Pada halaman antrean kerja (*Inquiries*, *Ticketing*), set `FilterKey` & `FilterValue` agar klik pada card langsung mem-filter DataTable (dan klik tombol **Lihat detail** memakai `event.stopPropagation()`).

### 3. Tombol, Card Grid, & Pemisahan Concern
- **Tactile Buttons**: `.btn-primary` dan `.btn-danger` menggunakan border lebih gelap + subtle `box-shadow` secara global di `_bootstrap-override.scss` agar konsisten dengan tombol putih ber-outline.
- **Anti-Clutter pada Card Grid**: Hindari menumpuk tanggal, nama, paket, dan badge status dalam 1 baris sempit. Gunakan struktur **3 lapisan vertikal** (Atas: tanggal + badge; Tengah: judul + sub-info; Bawah: metadata + nominal) dengan padding lega (`p-4`, `gap-3`).
- **Aksen Design System**: Selalu gunakan `var(--color-accent)` (`#5D866C`) untuk elemen aktif (seperti tanggal hari ini di kalender atau filter pill aktif), hindari warna biru default browser/library.
- **Query Khusus Halaman**: Jika sebuah halaman punya concern operasional khusus (seperti *BookingSchedule*), pisahkan query-nya ke interface/service tersendiri (mis. `IBookingQueryService`) di dalam modul terkait.


---

## 9. Tipografi, Tombol, & Disiplin Warna
- **Font Utama**: Gunakan self-hosted **`Timeless Sans`** (`wwwroot/fonts/timeless-sans/*.woff2` untuk web, `Internal/Assets/Fonts/TimelessSans-Sans*.ttf` untuk PDF `FileFontResolver`) dengan `-webkit-font-smoothing: antialiased` dan `letter-spacing` negatif pada heading (`h1`–`h4`).
- **Standar Tombol**:
  - Semua `.btn` seragam di `0.875rem` (**14px**) dan `shadow-sm` (kecuali tombol icon topbar pencarian, notifikasi, dan refresh yang wajib `shadow-none`).
  - Tombol solid (`.btn-primary`, `.btn-success`, `.btn-danger`) menggunakan warna border yang sama dengan background-nya.
  - Tombol aksi hapus (`.table-action--danger` dan item dropdown hapus) wajib menampilkan **teks dan icon berwarna danger**.
- **Disiplin Warna Badge & Status**:
  - Enum kategori/tipe (`TicketCategory`, `ServiceType`) **wajib netral abu-abu** (`#f3f4f6` / `#374151`) agar tidak terlalu warna-warni.
  - Fokus warna hanya pada **Status** (pill `border-radius: 9999px`, pastel lembut + teks kontras) dan **Prioritas** (`6px` dot bulat berwarna + teks hitam, tanpa background chip).

## 10. Pola Halaman Detail & Workflow Terarah
- **Halaman Detail (Non-Teknis & To the Point)**:
  - Gunakan **Hero Summary Card** di atas (judul/nama + status pill + kontak langsung klik `mailto:`/`tel:` + **3 Key Facts Strip**), diikuti konten 2 kolom/full-width yang proporsional.
  - Tabel embedded di dalam `.item-detail` memakai `min-height: 220px; max-height: 420px;` (bukan `60vh`) agar tidak menimbulkan whitespace kosong raksasa.
  - **Hierarki Aksi Aman**: Tempatkan maksimal 1 Primary CTA di kanan atas (`Kelola Alur` jika punya workflow), sedangkan aksi sekunder/destruktif (*Edit* & *Hapus*) dikelompokkan rapi di dalam dropdown `⋮` yang tingginya sejajar (`align-items-stretch` + `h-100`).
- **Batasan Halaman Workflow Terarah**:
  - Halaman **Workflow Terarah** (layout 2 kolom: Diagram Kerja ~42% / `col-xl-5` kiri + Wizard Aksi ~58% / `col-xl-7` kanan, plus tombol **`Proses`** di tabel utama) **HANYA** dibuat untuk proses bisnis kompleks dengan transisi status bertahap (seperti **Inquiries / Pesanan** dan **Ticketing / Tiket Bantuan**).
  - **JANGAN** membuat halaman Workflow untuk modul CMS yang sifatnya CRUD katalog/konten (seperti **Portfolios**, **StudioServices**, dan **StudioPackages**).
