import { useNavigate } from 'react-router-dom'

export default function Masuk() {
  const nav = useNavigate()
  return <form className="card mx-auto max-w-sm space-y-4 p-6" onSubmit={(e) => { e.preventDefault(); nav('/') }}>
    <h1 className="text-2xl">Masuk ke akun</h1>
    <label className="block text-xs font-medium">Email<input type="email" required className="field" placeholder="nama@email.com" /></label>
    <label className="block text-xs font-medium">Kata sandi<input type="password" required className="field" /></label>
    <button className="btn w-full">Masuk</button>
    <p className="text-xs text-clay">Belum punya akun? Daftar</p>
  </form>
}
