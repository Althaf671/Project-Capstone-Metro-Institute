#!/usr/bin/env bash
# scripts/deployment/deploy.sh
# Deploy production Handcraft API menggunakan docker-compose.prod.yml
# lengkap dengan backup DB opsional, health check, dan pembersihan image lama.

set -euo pipefail
source "$(dirname "$0")/../lib/common.sh"

cd "$PROJECT_ROOT"

COMPOSE_FILE="docker-compose.prod.yml"
HEALTH_URL="${HEALTH_URL:-http://127.0.0.1/health}"
HEALTH_RETRIES="${HEALTH_RETRIES:-20}"
HEALTH_INTERVAL="${HEALTH_INTERVAL:-3}"
SKIP_BACKUP=false

# 1. Parse argumen
while [[ $# -gt 0 ]]; do
    case "$1" in
        --skip-backup)
            SKIP_BACKUP=true
            shift
            ;;
        *)
            die "Argumen tidak dikenal: $1"
            ;;
    esac
done

# 2. Cek kebutuhan
require_command docker
require_command curl

[[ -f "$COMPOSE_FILE" ]] || die "File '$COMPOSE_FILE' tidak ditemukan di $PROJECT_ROOT."
[[ -f ".env" || -f ".env.production" ]] || die "File .env atau .env.production tidak ditemukan."

if [[ ! -f ".env" && -f ".env.production" ]]; then
    cp .env.production .env
    log_info ".env dibuat dari .env.production"
fi

load_env

# 3. Backup database sebelum deploy jika container db sedang berjalan
if [[ "$SKIP_BACKUP" == "false" ]] && docker compose -f "$COMPOSE_FILE" ps --status running --services 2>/dev/null | grep -qx db; then
    if [[ -x "$PROJECT_ROOT/scripts/database/backup.sh" ]]; then
        log_info "Menjalankan backup database sebelum deploy..."
        "$PROJECT_ROOT/scripts/database/backup.sh"
    fi
fi

# 4. Pull image terbaru dari GHCR dan jalankan container production
log_info "Mengunduh image terbaru dan menjalankan container production..."
docker compose -f "$COMPOSE_FILE" pull
docker compose -f "$COMPOSE_FILE" up -d --remove-orphans

# 5. Verifikasi health check
log_info "Menunggu endpoint health ($HEALTH_URL) siap..."
for ((i = 1; i <= HEALTH_RETRIES; i++)); do
    if curl -fsS "$HEALTH_URL" >/dev/null 2>&1; then
        log_info "Aplikasi sehat dan siap melayani traffic!"
        docker image prune -f >/dev/null 2>&1 || true
        exit 0
    fi

    log_info "Percobaan $i/$HEALTH_RETRIES belum siap, menunggu ${HEALTH_INTERVAL}s..."
    sleep "$HEALTH_INTERVAL"
done

docker compose -f "$COMPOSE_FILE" logs --tail=50
die "Health check gagal setelah $HEALTH_RETRIES percobaan."
