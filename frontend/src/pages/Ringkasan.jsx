import { Link, Navigate, useLocation, useNavigate } from 'react-router-dom'
import { products, rupiah } from '../data'

const find = (id) => products.find((p) => p.id === id)

export default function Ringkasan({ add }) {
  const b = useLocation().state
  const nav = useNavigate()
  if (!b) return <Navigate to="/katalog" />
  const p = find(b.productId)
  const rows = [['Produk', p.name], ['Jumlah', `${b.qty} buah`], ['Jadwal ambil', `${b.date}, ${b.time}`], ['Nama', b.name], ['Pembayaran', 'Bayar di toko'], ['Total', rupiah(p.price * b.qty)]]
  const confirm = () => {
    const booking = { ...b, code: `RC-${b.date.match(/\d+/)[0]}12-${String(Date.now()).slice(-3)}`, status: 'Menunggu konfirmasi' }
    add(booking)
    nav('/berhasil', { state: booking, replace: true })
  }
  return <>
    <Link className="text-sm font-medium text-clay" to={`/booking/${p.id}`} state={b}>‹ Ubah data</Link>
    <h1 className="mt-4 mb-5 text-3xl">Periksa booking Anda</h1>
    <div className="card max-w-md space-y-2 p-5 text-sm">
      {rows.map(([k, v]) => <p key={k} className="flex justify-between gap-4"><span className="text-black/50">{k}</span><b className="text-right">{v}</b></p>)}
      <button onClick={confirm} className="btn mt-2 w-full">Konfirmasi Booking</button>
    </div>
  </>
}
