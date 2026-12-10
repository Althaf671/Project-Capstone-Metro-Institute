# Nginx (DRAFT)

Nginx berperan sebagai **reverse proxy** di depan app ASP.NET Core: browser bicara ke nginx, nginx meneruskan ke container `app`, lalu mengembalikan jawabannya. Nginx juga menangani HTTPS, header keamanan, kompresi, dan rate limit kasar.

```
Browser -> nginx (:80 / :443) -> app:8080 (ASP.NET Core) -> PostgreSQL
```

## Struktur

```
nginx/
  default.conf       Lokal (development): HTTP saja
  production.conf    VPS (production): HTTPS, domain, keamanan, rate limit
  README.md
```

Nginx hanya memuat **satu** file, yaitu yang di-mount ke `/etc/nginx/conf.d/default.conf` di dalam container. Pemilihan file dilakukan di docker-compose, bukan oleh nginx.

## Perbedaan dua konfigurasi

| Aspek | default.conf (lokal) | production.conf (VPS) |
|---|---|---|
| Port | 80 | 80 (certbot dan redirect) dan 443 |
| `server_name` | `_` (semua) | `barcelle.my.id`, `www.barcelle.my.id` |
| SSL | Tidak ada | Let's Encrypt |
| Redirect HTTP ke HTTPS | Tidak | Ya (301) |
| Header keamanan | Tidak | HSTS, nosniff, X-Frame-Options, Referrer-Policy |
| Gzip | Tidak | Ya |
| Rate limit | Tidak | Ya (umum dan login) |
| `server_tokens` | Default | `off` (versi nginx disembunyikan) |

## default.conf (lokal)

| Direktif | Fungsi |
|---|---|
| `upstream app { server app:8080; }` | Tujuan proxy. `app` adalah nama service di docker-compose; 8080 adalah port default container .NET 8+ |
| `listen 80` | Dengarkan HTTP di port 80 |
| `server_name _` | Terima domain apa pun |
| `client_max_body_size 5m` | Batas ukuran upload. Bawaan nginx 1 MB, sehingga upload gambar akan gagal (413) tanpa ini |
| `proxy_pass http://app` | Teruskan request ke upstream |
| `proxy_http_version 1.1` | Pakai HTTP/1.1 ke app |
| `proxy_read_timeout 60s` | Batas tunggu jawaban dari app |

Header yang dikirim ke app:

| Header | Isi |
|---|---|
| `Host` | Host asli yang diminta browser |
| `X-Real-IP` | IP pengunjung |
| `X-Forwarded-For` | IP pengunjung (**ditimpa**, bukan ditambah, sehingga klien tidak bisa menyisipkan IP palsu) |
| `X-Forwarded-Proto` | Skema asli (`http` atau `https`) |

## production.conf (VPS)

**Rate limit** (didefinisikan di luar blok `server`):

| Zona | Batas | Dipakai untuk |
|---|---|---|
| `general` | 20 request/detik per IP, burst 40 | Semua path |
| `login` | 5 request/menit per IP, burst 5 | `/Identity/Login` |

Melebihi batas dijawab dengan status 429. Rate limit di nginx bersifat kasar (anti-flood); rate limit yang tahu konteks (per user, per endpoint) tetap di .NET.

**Blok port 80**: hanya melayani verifikasi certbot (`/.well-known/acme-challenge/`) dan mengalihkan semua yang lain ke HTTPS.

**Blok port 443**: melayani pengguna dengan TLS 1.2 dan 1.3, header keamanan, gzip, rate limit, lalu proxy ke app.

## Penerusan IP asli ke .NET

Rate limit dan audit log di .NET bergantung pada IP pengunjung yang akurat.

1. Nginx menaruh IP pengunjung di `X-Forwarded-For` (`$remote_addr`).
2. .NET membaca header itu lewat `UseForwardedHeaders()` dan mengisi `HttpContext.Connection.RemoteIpAddress`.
3. Rate limiter dan audit logger memakai `RemoteIpAddress`, jangan membaca header secara langsung.

Sisi .NET (paling awal di pipeline):

```csharp
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.ForwardLimit = 1;
    o.KnownNetworks.Clear();
    o.KnownProxies.Clear();
    o.KnownNetworks.Add(new IPNetwork(IPAddress.Parse("172.28.0.0"), 16)); // subnet jaringan docker
});

app.UseForwardedHeaders();
```

`X-Forwarded-Proto` penting: tanpa itu `Request.Scheme` selalu `http`, dan cookie dengan `SecurePolicy = Always` membuat login gagal di VPS.

Di lokal, IP yang terbaca adalah IP gateway Docker (`172.x.x.x`); itu normal. IP asli baru terlihat di VPS.

## Cara pakai

### Lokal

Compose memasang `default.conf`:

```yaml
nginx:
  image: nginx:alpine
  ports:
    - "80:80"
  volumes:
    - ./nginx/default.conf:/etc/nginx/conf.d/default.conf:ro
  depends_on:
    - app
```

Service `app` memakai `expose: ["8080"]` (bukan `ports`), sehingga hanya bisa diakses lewat nginx.

### Production (VPS)

File override `docker-compose.prod.yml` mengganti file yang dipasang dan membuka port 443:

```yaml
services:
  nginx:
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./nginx/production.conf:/etc/nginx/conf.d/default.conf:ro
      - ./certbot/conf:/etc/letsencrypt:ro
      - ./certbot/www:/var/www/certbot:ro
```

```bash
docker compose -f docker-compose.yml -f docker-compose.prod.yml up -d
```

Nilai `volumes` di file override **menggantikan** (bukan menambah) yang ada di file dasar, jadi semua mount yang dibutuhkan harus ditulis lengkap.

## Urutan setup pertama di VPS

Blok 443 merujuk file sertifikat yang belum ada pada awalnya. Kalau `production.conf` lengkap langsung dipasang, nginx gagal start (`cannot load certificate`).

1. Arahkan DNS record `A` untuk `barcelle.my.id` dan `www` ke IP publik VPS.
2. Buka port 80 dan 443 di firewall provider (Security Group/Firewall di panel) dan di OS (`ufw allow 80,443/tcp`). Port 22 tetap dibuka; port 5432 (Postgres) jangan dibuka.
3. Pasang dulu versi yang hanya berisi blok port 80 (tanpa blok 443).
4. Terbitkan sertifikat dengan certbot.
5. Pasang `production.conf` lengkap, lalu `nginx -t` dan reload.

Catatan: kalau VPS Tencent berada di region mainland China, domain butuh izin ICP. Di luar mainland (Jakarta, Singapore) tidak perlu.

## Perintah berguna

```bash
docker compose exec nginx nginx -t          # cek sintaks
docker compose exec nginx nginx -s reload   # terapkan perubahan tanpa restart
docker compose logs nginx                   # lihat log
```

## Troubleshooting

| Gejala | Penyebab dan solusi |
|---|---|
| `502 Bad Gateway` | App belum jalan, atau nama/port di `upstream` salah |
| `413 Request Entity Too Large` | Naikkan `client_max_body_size` |
| `host not found in upstream "app"` | Nama service di compose tidak sama dengan yang di `upstream` |
| `unexpected ";"` saat `nginx -t` | Ada `;` setelah `}` penutup blok; hapus |
| `cannot load certificate` | Sertifikat belum diterbitkan atau path salah; ikuti urutan setup di atas |
| `429 Too Many Requests` | Kena rate limit; tunggu atau naikkan batas zona |
| IP di log .NET selalu IP nginx | `UseForwardedHeaders()` belum dipasang, atau subnet di `KnownNetworks` tidak cocok |
| Login gagal di VPS padahal benar | `X-Forwarded-Proto` tidak sampai, sehingga cookie `Secure` ditolak |
| Rate limit mengenai semua orang sekaligus | Ada proxy lain (misalnya Cloudflare) di depan nginx; lihat bagian berikut |

## Bila memakai Cloudflare

IP yang dilihat nginx menjadi IP Cloudflare, bukan pengunjung, sehingga rate limit dan audit log salah. Perlu `real_ip_header CF-Connecting-IP` dan `set_real_ip_from` untuk daftar IP Cloudflare. Konfigurasi di dokumen ini mengasumsikan **tanpa** Cloudflare.

## Catatan keamanan

- `X-Frame-Options "DENY"` memblokir halaman bila ditampilkan di iframe.
- `Strict-Transport-Security` membuat browser menolak HTTP selama setahun; pasang hanya setelah HTTPS terbukti stabil.
- Path login di `location = /Identity/Login` harus sama dengan route login aslinya.