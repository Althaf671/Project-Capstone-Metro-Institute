import { Link } from 'react-router-dom'
import { rupiah } from '../data'
import Gambar from './Gambar'

const Kartu = ({ product: p }) => (
  <Link to={`/produk/${p.id}`} className="card overflow-hidden transition hover:shadow-md">
    <Gambar product={p} className="aspect-[4/3] w-full" />
    <div className="p-3 text-sm">
      <p className="text-xs text-black/50">{p.category}</p>
      <p className="font-semibold">{p.name}</p>
      <p className="font-bold text-clay">{rupiah(p.price)}</p>
      <p className="text-xs text-black/50">Bisa dibooking</p>
    </div>
  </Link>
)

export default Kartu
