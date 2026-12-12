import { useState } from 'react'
import { products } from '../data'
import Kartu from '../components/Kartu'
import TombolFilter from '../components/TombolFilter'

export default function Katalog() {
  const [kategoriTerpilih, setKategoriTerpilih] = useState('Semua')
  const [kataKunci, setKataKunci] = useState('')

  const daftarTampil = products.filter(
    (item) =>
      (kategoriTerpilih === 'Semua' || item.category === kategoriTerpilih) &&
      item.name.toLowerCase().includes(kataKunci.toLowerCase())
  )

  const daftarKategori = ['Semua', ...products.map((item) => item.category)]

  return (
    <div>
      <h1 className="text-3xl">Katalog</h1>

      <div className="my-5 flex flex-wrap items-end gap-4">
        <label className="w-full text-xs font-medium md:w-72">
          Cari produk
          <input
            className="field"
            placeholder="Contoh: tas anyaman"
            value={kataKunci}
            onChange={(e) => setKataKunci(e.target.value)}
          />
        </label>
        <TombolFilter
          items={daftarKategori}
          value={kategoriTerpilih}
          onChange={setKategoriTerpilih}
        />
      </div>

      {daftarTampil.length === 0 && <p>Produk tidak ditemukan.</p>}

      <div className="grid grid-cols-2 gap-4 md:grid-cols-4">
        {daftarTampil.map((item) => (
          <Kartu key={item.id} product={item} />
        ))}
      </div>
    </div>
  )
}