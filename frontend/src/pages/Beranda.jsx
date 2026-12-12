import { Link } from 'react-router-dom'
import { products } from '../data'
import Gambar from '../components/Gambar'
import Kartu from '../components/Kartu'

const grid = 'grid grid-cols-2 gap-4 md:grid-cols-4'

export default function Beranda() {
  const steps = [['Pilih produk', 'Lihat katalog dan pilih karya perajin.'], ['Tentukan jadwal', 'Pilih tanggal dan jam pengambilan.'], ['Ambil di toko', 'Tunjukkan kode booking, lalu bayar.']]
  return <>
    <section className="grid items-center gap-8 md:grid-cols-2">
      <div>
        <h1 className="text-4xl leading-tight">Kerajinan tangan lokal,<br />siap dibooking</h1>
        <p className="mt-3 max-w-md text-black/60">Pilih karya perajin, tentukan jadwal ambil, bayar di toko. Tidak perlu khawatir kehabisan.</p>
        <div className="mt-5 flex gap-3"><Link className="btn" to="/katalog">Lihat Katalog</Link><Link className="btn btn-outline" to="/booking-saya">Booking Saya</Link></div>
      </div>
      <Gambar product={products[2]} className="aspect-[10/7] w-full rounded-xl" />
    </section>
    <h2 className="mt-10 mb-4 text-2xl">Produk pilihan</h2>
    <div className={grid}>{products.slice(0, 4).map((p) => <Kartu key={p.id} product={p} />)}</div>
    <h2 className="mt-10 mb-4 text-2xl">Cara booking</h2>
    <ol className="grid gap-4 md:grid-cols-3">{steps.map(([t, d], i) => <li key={t} className="card p-4"><b>{i + 1}. {t}</b><p className="text-sm text-black/60">{d}</p></li>)}</ol>
  </>
}
