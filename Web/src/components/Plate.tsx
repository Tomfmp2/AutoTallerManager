/** Placa del vehículo, como se lee en la calle: letras, punto y números. */
export function Plate({ text, size = 'md' }: { text: string | null; size?: 'md' | 'lg' }) {
  if (!text) return <span className="text-steel">Sin placa</span>;
  const [, letters, digits] = /^([A-Z]{3})(\d.*)$/.exec(text) ?? [];
  const sizes = size === 'lg' ? 'min-w-38 border-[3px] px-4 py-1 text-center text-4xl' : 'min-w-20 border-2 px-2 text-center text-lg leading-7';
  return (
    <span aria-label={`Placa ${text}`} role="img"
      className={`inline-block shrink-0 rounded-[5px] border-ink bg-plate font-plate font-semibold tracking-wide whitespace-nowrap text-ink ${sizes}`}>
      {letters ? <>{letters}<span className="mx-0.5">·</span>{digits}</> : text}
    </span>
  );
}

export function BrandPlate({ large = false }: { large?: boolean }) {
  return (
    <span className={`inline-flex flex-col items-center rounded-[7px] border-ink bg-plate font-plate font-semibold text-ink ring-plate ${
      large ? 'border-4 px-7 py-2 ring-4' : 'border-2 px-3 py-0.5 ring-2'}`}>
      <span className={`leading-none tracking-wide ${large ? 'text-6xl sm:text-7xl' : 'text-2xl'}`}>AUTOTALLER</span>
      <span className={`leading-tight tracking-[0.3em] ${large ? 'text-xl' : 'text-[0.7rem]'}`}>MANAGER</span>
    </span>
  );
}
