import { useState } from 'react'
import { BrowserRouter, Routes, Route } from 'react-router-dom'
import { initialBookings } from './data'
import Navbar from './components/Navbar'
import Beranda from './pages/Beranda'
import Katalog from './pages/Katalog'
import Detail from './pages/Detail'
import FormBooking from './pages/FormBooking'
import Ringkasan from './pages/Ringkasan'
import Berhasil from './pages/Berhasil'
import BookingSaya from './pages/BookingSaya'
import Masuk from './pages/Masuk'

export default function App() {
  const [bookings, setBookings] = useState(initialBookings)
  return <BrowserRouter>
    <Navbar />
    <main className="mx-auto max-w-6xl px-6 py-8">
      <Routes>
        <Route path="/" element={<Beranda />} />
        <Route path="/katalog" element={<Katalog />} />
        <Route path="/produk/:id" element={<Detail />} />
        <Route path="/booking/:id" element={<FormBooking />} />
        <Route path="/ringkasan" element={<Ringkasan add={(b) => setBookings((l) => [b, ...l])} />} />
        <Route path="/berhasil" element={<Berhasil />} />
        <Route path="/booking-saya" element={<BookingSaya bookings={bookings} />} />
        <Route path="/masuk" element={<Masuk />} />
        <Route path="*" element={<Beranda />} />
      </Routes>
    </main>
  </BrowserRouter>
}
