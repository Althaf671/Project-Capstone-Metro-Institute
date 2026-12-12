import { Link, Navigate, useParams } from 'react-router-dom'
import { products, rupiah } from '../data'
import Gambar from '../components/Gambar'

const find = (id) => products.find((p) => p.id === id)

export default function Detail() {
  const p = find(useParams().id)
  if (!p) return <Navigate to="/katalog" />
  return <>
    <Link to="/katalog" className="text-sm font-medium text-clay">‹ Kembali ke Katalog</Link>
    <div className="mt-5 grid gap-8 md:grid-cols-2">
      <Gambar product={p} className="aspect-[4/3] w-full rounded-xl" />
      <div className="space-y-3">
        <p className="text-sm text-black/50">{p.category}</p>
        <h1 className="text-3xl">{p.name}</h1>
        <p className="text-2xl font-bold text-clay">{rupiah(p.price)}</p>
        <span className="inline-block rounded-full bg-green-100 px-3 py-1 text-xs font-medium text-leaf">Tersedia dibooking</span>
        <p className="max-w-md text-black/60">Dibuat dengan tangan oleh perajin lokal. Kuat dan cocok untuk dipakai harian.</p>
        <Link className="btn" to={`/booking/${p.id}`}>Booking Sekarang</Link>
      </div>
    </div>
  </>
}
