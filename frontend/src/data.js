// Data contoh sesuai desain. Ganti dengan fetch('/api/...') setelah response backend punya field.
export const products = [
  { id: 'tas-pandan', name: 'Tas Anyaman Pandan', category: 'Anyaman', price: 185000, art: 'bag', bg: '#f2dcd2' },
  { id: 'vas-liat', name: 'Vas Tanah Liat', category: 'Keramik', price: 120000, art: 'vase', bg: '#dfe7dc' },
  { id: 'keranjang-rotan', name: 'Keranjang Rotan', category: 'Rotan', price: 150000, art: 'basket', bg: '#f7e5c6' },
  { id: 'mangkuk-kayu', name: 'Mangkuk Kayu', category: 'Kayu', price: 75000, art: 'bowl', bg: '#ece4df' },
  { id: 'makrame', name: 'Hiasan Makrame', category: 'Serat', price: 135000, art: 'macrame', bg: '#dfe7dc' },
  { id: 'lampu-bambu', name: 'Lampu Bambu', category: 'Bambu', price: 210000, art: 'lamp', bg: '#f2dcd2' },
]
export const dates = ['Sab, 19 Des', 'Min, 20 Des', 'Sen, 21 Des', 'Sel, 22 Des']
export const times = ['10.00', '13.00', '15.00', '17.00']
export const initialBookings = [
  { code: 'RC-1412-009', productId: 'vas-liat', date: 'Sen, 14 Des', time: '10.00', status: 'Siap diambil' },
  { code: 'RC-0212-003', productId: 'mangkuk-kayu', date: 'Rab, 2 Des', time: '15.00', status: 'Selesai' },
]
export const rupiah = (n) => 'Rp' + n.toLocaleString('id-ID')
