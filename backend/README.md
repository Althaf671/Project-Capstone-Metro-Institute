# Cara menjalankan di lokal
make
make backup
make clean                          # hanya bin/obj
make reset                          # hapus semua + backup pengaman + setup ulang
make reset ARGS="--no-backup"       # hapus semua tanpa backup
make reset ARGS="--yes"             # lewati konfirmasi, backup tetap jalan
make reset ARGS="--no-backup --yes" # tercepat dan paling berbahaya
make restore FILE=backups/barcelle_dev_{timestamp}.sql.gz