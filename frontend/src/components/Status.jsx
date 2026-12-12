const tones = { 'Menunggu konfirmasi': 'bg-amber-100 text-amber-900', 'Siap diambil': 'bg-green-100 text-leaf', Selesai: 'bg-stone-200 text-stone-700' }
const Status = ({ value }) => <span className={`rounded-full px-3 py-1 text-xs font-medium ${tones[value]}`}>{value}</span>

export default Status
