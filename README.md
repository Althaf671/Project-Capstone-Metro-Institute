# Handcraft — Shinee Platform

Monorepo untuk platform **Handcraft (Shinee)** yang terdiri dari **Backend REST API (.NET 10 Modular Monolith)** dan **Frontend Web App (React + Vite)**.

- **Production API**: `https://api.shinee.my.id`
- **Health Check**: `https://api.shinee.my.id/health`
- **Frontend**: `https://shinee.my.id`

---

## Arsitektur & Tech Stack

### Backend (`backend/`)
- **Runtime & Framework**: .NET 10, ASP.NET Core Minimal APIs (Modular Monolith)
- **Database & ORM**: PostgreSQL 17, Entity Framework Core (Central Package Management)
- **Authentication & Authorization**:
  - Dual-scheme via ASP.NET Core Policy Scheme (`SmartAuth`) & Strategy Pattern (`IAuthSessionStrategy`)
  - **ASP.NET Core Identity Auth Ticket** (HttpOnly Cookie + CSRF Anti-Forgery)
  - **JWT Bearer** + **Refresh Token Rotation** (SHA-256 hash store & reuse detection)
- **Error Handling**: RFC 9457 Problem Details (`application/problem+json`)
- **Reliability & Security**: Transactional Outbox Pattern, Audit Logging, Rate Limiting, CORS, Input Sanitization (`HtmlSanitizer`)
- **Media Storage**: Cloudinary (`IStorageService`)
- **Observability**: OpenTelemetry Tracing (Console & OTLP Exporter)
- **API Docs**: Built-in OpenAPI + Scalar UI (`/scalar` pada Development)

### Frontend (`frontend/`)
- **Framework**: React + Vite

### Infrastructure & CI/CD
- **Containerization**: Docker & Docker Compose (`postgres:17-alpine`, `HandcraftApi`, `nginx:alpine`)
- **CI/CD**: GitHub Actions (`.github/workflows/ci.yml` & `.github/workflows/cd.yml`) → build image `linux/amd64` → push ke **GitHub Container Registry (GHCR)** → auto-deploy ke VPS via SSH.

---

## Struktur Repositori

```text
.
├── .github/workflows/          # Backend CI (build/test/lint) & CD (GHCR + VPS deploy)
├── backend/
│   ├── src/
│   │   ├── Extensions/         # DI, middleware pipeline, DB initialization
│   │   ├── Infrastructures/    # Identity, Persistance, Outbox, Storage, Auditing, Observability
│   │   ├── Modules/            # Modul bisnis (Catalog, dll.)
│   │   └── SharedKernel/       # Abstractions, Result, ValueObjects, Helpers, Errors
│   ├── nginx/config/           # Konfigurasi reverse proxy Nginx (dev & production)
│   ├── scripts/                # Automation scripts (setup, run, migrate, backup, deploy, vps-setup)
│   ├── docker-compose.yml      # Stack lokal (Development)
│   ├── docker-compose.prod.yml # Stack production (GHCR image + Postgres + Nginx)
│   ├── dockerfile              # Multi-stage .NET 10 Docker build
│   └── Makefile                # Shortcut perintah pengembangan lokal
├── frontend/                   # Aplikasi web React + Vite
└── Handcraft.slnx              # .NET Solution file
```

---

## Menjalankan Secara Lokal

### Prasyarat
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Docker & Docker Compose](https://www.docker.com/)
- [Node.js 20+](https://nodejs.org/) (untuk frontend)

### 1. Backend
```bash
cd backend

# Siapkan environment lokal & jalankan PostgreSQL
make setup

# Jalankan migrasi database lokal
make migrate-local

# Jalankan API (akses Scalar UI di http://localhost:<port>/scalar)
make run
```

### 2. Frontend
```bash
cd frontend
npm install
npm run dev
```

---

## Daftar Endpoint Utama

| Group | Method | Endpoint | Auth |
|---|---|---|---|
| **System** | `GET` | `/health` | Publik |
| **Identity** | `POST` | `/identity/login` | Publik |
| | `POST` | `/identity/refresh` | Publik |
| | `POST` | `/identity/logout` | Publik |
| | `GET` | `/identity/csrf-token` | Publik |
| **Product Category** | `GET` | `/product-category?page=1&pageSize=20` | Publik |
| | `GET` | `/product-category/{slug}` | Publik |
| | `GET` | `/product-category/detail/{id}` | Authorize |
| | `POST` | `/product-category` | Authorize |
| | `PUT` | `/product-category/{id}` | Authorize |
| | `DELETE` | `/product-category/{id}` | Authorize |
| **Product Item** | `GET` | `/product-item?page=1&pageSize=20` | Publik |
| | `GET` | `/product-item/category/{categoryId}` | Publik |
| | `GET` | `/product-item/slug/{slug}` | Publik |
| | `GET` | `/product-item/{id}` | Authorize |
| | `POST` | `/product-item` | Authorize |
| | `PUT` | `/product-item/{id}` | Authorize |
| | `DELETE` | `/product-item/{id}` | Authorize |

---

## Production Deployment

1. **Provisioning VPS baru** (Ubuntu/Debian, dijalankan sekali sebagai `root`):
   ```bash
   sudo bash backend/scripts/deployment/vps-setup.sh
   ```
2. **Environment Production**: buat `/var/www/Handcraft/backend/.env.production` (mengacu ke `backend/.env.example`) berisi kredensial PostgreSQL, `Jwt__SecretKey`, `AdminCredentials__*`, `Storage__Cloudinary__*`, dan `Cors__AllowedOrigins__0`.
3. **Auto-Deploy**: setiap push ke branch `main` pada folder `backend/` otomatis memicu `.github/workflows/cd.yml` untuk membangun image `linux/amd64`, push ke GHCR, pull di VPS, auto-backup DB, menjalankan migrasi & seeding, serta verifikasi `/health`.
