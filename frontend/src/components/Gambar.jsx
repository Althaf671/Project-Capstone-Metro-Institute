const shapes = {
  bag: <><path d="M70 65c0-45 60-45 60 0" fill="none" stroke="#6b3a1f" strokeWidth="6"/><path d="M45 65h110l-14 75H59z" fill="#d39552"/><path d="M50 90h100M55 115h90M75 65v75M100 65v75M125 65v75" stroke="#a96f36" strokeWidth="3"/></>,
  vase: <><path d="M85 25h30l-5 25c55 25 40 100 10 100H80c-30 0-45-75 10-100z" fill="#9a3f23"/><path d="M62 92h76" stroke="#f2dcd2" strokeWidth="5"/></>,
  basket: <><path d="M70 75c0-48 60-48 60 0" fill="none" stroke="#6b3a1f" strokeWidth="6"/><path d="M40 72h120c-5 90-115 90-120 0z" fill="#ae7436"/><path d="M45 92h110M52 112h96" stroke="#7d4f22" strokeWidth="4"/></>,
  bowl: <><path d="M40 75c5 90 115 90 120 0z" fill="#6f3f22"/><ellipse cx="100" cy="75" rx="60" ry="13" fill="#ae7436"/></>,
  macrame: <path d="M50 30h100M60 30l40 75 40-75M70 30v100M90 30l10 135M110 30v125M130 30v100" fill="none" stroke="#ae7436" strokeWidth="4"/>,
  lamp: <><path d="M100 10v35" stroke="#6b3a1f" strokeWidth="4"/><ellipse cx="100" cy="135" rx="22" ry="12" fill="#fbeac0"/><path d="M80 45h40l30 85H50z" fill="#d39552"/><path d="M92 45L78 130M108 45l14 85M100 45v85" stroke="#6b3a1f" strokeWidth="3"/></>,
}

const Gambar = ({ product, className = '' }) => (
  <svg viewBox="0 0 200 180" role="img" aria-label={product.name} className={className} style={{ background: product.bg }}>{shapes[product.art]}</svg>
)

export default Gambar
