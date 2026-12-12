import { Link, Navigate, useLocation } from 'react-router-dom'
import Status from '../components/Status'

export default function Berhasil() {
  const b = useLocation().state
  if (!b) return <Navigate to="/" />
  return <div className="card mx-auto max-w-sm space-y-3 p-6 text-center">
    <p className="text-3xl text-leaf">✓</p>
    <h1 className="text-2xl">Booking berhasil dibuat</h1>
    <p className="text-lg font-bold text-clay">Kode booking: {b.code}</p>
    <Status value={b.status} />
    <p className="text-sm text-black/60">Ambil pada {b.date} pukul {b.time}</p>
    <div className="flex justify-center gap-2"><Link className="btn" to="/booking-saya">Lihat Booking Saya</Link><Link className="btn btn-outline" to="/">Kembali ke Beranda</Link></div>
  </div>
}
