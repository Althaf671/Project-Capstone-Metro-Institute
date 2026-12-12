import { useState } from 'react'
import { Link, Navigate, useLocation, useNavigate, useParams } from 'react-router-dom'
import { products, dates, times, rupiah } from '../data'
import Gambar from '../components/Gambar'
import TombolFilter from '../components/TombolFilter'

const find = (id) => products.find((p) => p.id === id)

export default function FormBooking() {
  const p = find(useParams().id)
  const nav = useNavigate()
  const old = useLocation().state
  const [f, setF] = useState(old ?? { date: dates[0], time: times[1], qty: 1, name: '', phone: '', note: '' })
  if (!p) return <Navigate to="/katalog" />
  const set = (k) => (v) => setF({ ...f, [k]: v?.target ? v.target.value : v })
  const input = (k, label, props) => <label className="block text-xs font-medium">{label}<input className="field" value={f[k]} onChange={set(k)} {...props} /></label>
  const submit = (e) => { e.preventDefault(); nav('/ringkasan', { state: { ...f, productId: p.id } }) }
  return <>
    <Link to={`/produk/${p.id}`} className="text-sm font-medium text-clay">‹ Kembali ke Detail</Link>
    <h1 className="mt-4 mb-5 text-3xl">Booking produk</h1>
    <div className="grid items-start gap-5 md:grid-cols-[2fr_1fr]">
      <form onSubmit={submit} className="card space-y-4 p-5">
        <div className="space-y-1 text-xs font-medium"><p>Tanggal ambil</p><TombolFilter items={dates} value={f.date} onChange={set('date')} /></div>
        <div className="space-y-1 text-xs font-medium"><p>Jam ambil</p><TombolFilter items={times} value={f.time} onChange={set('time')} /></div>
        {input('qty', 'Jumlah', { type: 'number', min: 1, required: true })}
        {input('name', 'Nama lengkap', { placeholder: 'Nama pemesan', required: true })}
        {input('phone', 'Nomor WhatsApp', { type: 'tel', placeholder: '08xx-xxxx-xxxx', required: true })}
        {input('note', 'Catatan (opsional)', { placeholder: 'Contoh: tolong dibungkus kado' })}
        <button className="btn w-full">Lanjut ke Ringkasan</button>
      </form>
      <aside className="card p-3 text-sm">
        <Gambar product={p} className="aspect-[4/3] w-full rounded-md" />
        <p className="mt-3 font-semibold">{p.name}</p>
        <p className="flex justify-between">Harga<span>{rupiah(p.price)}</span></p>
        <p className="flex justify-between">Total<b className="text-clay">{rupiah(p.price * f.qty)}</b></p>
      </aside>
    </div>
  </>
}
