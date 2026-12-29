/** Filtro de una sola opción. En el teléfono se desplaza de lado. */
export function Tabs<T extends string>({ label, options, value, onChange }: {
  label: string;
  options: readonly { id: T; label: string }[];
  value: T;
  onChange: (id: T) => void;
}) {
  return (
    <div role="group" aria-label={label} className="flex gap-1 overflow-x-auto pb-1">
      {options.map((option) => (
        <button key={option.id} type="button" aria-pressed={option.id === value} onClick={() => onChange(option.id)}
          className={`rounded-control px-3 py-2 whitespace-nowrap transition-colors ${
            option.id === value ? 'bg-ink font-medium text-white' : 'text-steel hover:bg-line/60 hover:text-ink'}`}>
          {option.label}
        </button>
      ))}
    </div>
  );
}
