import { Link, NavLink } from 'react-router-dom'

export default function Navbar() {
  const links = [['/', 'Beranda'], ['/katalog', 'Katalog'], ['/booking-saya', 'Booking Saya'], ['/masuk', 'Masuk']]
  return (
    <header className="border-b border-black/5 bg-white">
      <nav className="mx-auto flex max-w-6xl flex-wrap items-center justify-between gap-2 px-6 py-3">
        <Link to="/" className="font-serif text-xl font-bold text-clay">Rangkai Craft</Link>
        <div className="flex gap-6 text-sm font-medium">{links.map(([to, t]) => <NavLink key={to} to={to} className={({ isActive }) => (isActive ? 'text-clay' : '')}>{t}</NavLink>)}</div>
      </nav>
    </header>
  )
}
