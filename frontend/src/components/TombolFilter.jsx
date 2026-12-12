const TombolFilter = ({ items, value, onChange }) => (
  <div className="flex flex-wrap gap-2">
    {items.map((i) => (
      <button type="button" key={i} aria-pressed={i === value} onClick={() => onChange(i)}
        className={`rounded-full border px-4 py-1.5 text-xs font-medium ${i === value ? 'border-leaf bg-leaf text-white' : 'border-black/10 bg-white'}`}>{i}</button>
    ))}
  </div>
)

export default TombolFilter
