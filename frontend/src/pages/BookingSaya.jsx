import { useState } from 'react'
import { Link } from 'react-router-dom'
import { products } from '../data'
import Gambar from '../components/Gambar'
import TombolFilter from '../components/TombolFilter'
import Status from '../components/Status'

const find = (id) => products.find((p) => p.id === id)

export default function BookingSaya({ bookings }) {
  const [tab, setTab] = useState('Semua')
  const list = bookings.filter((b) => tab === 'Semua' || b.status.startsWith(tab))
  return <div className="max-w-4xl">
    <h1 className="mb-4 text-3xl">Booking Saya</h1>
    <TombolFilter items={['Semua', 'Menunggu', 'Siap diambil', 'Selesai']} value={tab} onChange={setTab} />
    <ul className="mt-5 space-y-3">{list.map((b) => { const p = find(b.productId); return (
      <li key={b.code} className="card flex flex-wrap items-center gap-4 p-3">
        <Gambar product={p} className="h-16 w-20 rounded-md" />
        <div className="flex-1"><p className="font-semibold">{p.name}</p><p className="text-xs text-black/50">{b.code} • {b.date}, {b.time}</p></div>
        <Status value={b.status} />
      </li>) })}</ul>
    {!list.length && <p className="text-sm">Belum ada booking di sini. <Link className="text-clay underline" to="/katalog">Lihat katalog</Link></p>}
  </div>
}
