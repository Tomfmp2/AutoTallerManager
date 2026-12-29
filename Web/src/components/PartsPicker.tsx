import { Minus, Plus, Trash2 } from 'lucide-react';
import { useId, useState } from 'react';
import { withQuery } from '../lib/api';
import { money } from '../lib/format';
import type { Page, Part } from '../lib/types';
import { useApi } from '../lib/useApi';
import { useDebounced } from '../lib/useDebounced';
import { Load } from './Feedback';

export interface PickedPart {
  partId: number;
  descripcion: string;
  precio: number;
  cantidad: number;
}

/** Busca repuestos en el inventario y arma la lista que necesita el trabajo. */
export function PartsPicker({ picked, onChange }: { picked: PickedPart[]; onChange: (parts: PickedPart[]) => void }) {
  const [search, setSearch] = useState('');
  const term = useDebounced(search.trim());
  const results = useApi<Page<Part>>(term ? withQuery('repuestos', { search: term, pageSize: 6 }) : null, { keepPrevious: true });
  const searchId = useId();

  const setQuantity = (partId: number, cantidad: number) =>
    onChange(picked.map((part) => (part.partId === partId ? { ...part, cantidad: Math.max(1, cantidad) } : part)));

  const add = (part: Part) => {
    const current = picked.find(({ partId }) => partId === part.id);
    if (current) setQuantity(part.id, current.cantidad + 1);
    else onChange([...picked, { partId: part.id, descripcion: part.descripcion, precio: part.precioUnitario, cantidad: 1 }]);
    setSearch('');
  };

  const total = picked.reduce((sum, part) => sum + part.precio * part.cantidad, 0);

  return (
    <fieldset>
      <legend className="mb-1 font-medium">Repuestos <span className="font-normal text-steel">(opcional)</span></legend>
      {picked.length > 0 && (
        <ul className="mb-3 divide-y divide-line rounded-control border border-line">
          {picked.map((part) => (
            <li key={part.partId} className="flex flex-wrap items-center gap-x-4 gap-y-2 px-3 py-2">
              <span className="min-w-40 flex-1">{part.descripcion}</span>
              <span className="flex items-center gap-1">
                <IconButton label={`Quitar una unidad de ${part.descripcion}`} disabled={part.cantidad === 1} onClick={() => setQuantity(part.partId, part.cantidad - 1)}>
                  <Minus aria-hidden className="size-4" />
                </IconButton>
                <span className="w-8 text-center tabular-nums">{part.cantidad}</span>
                <IconButton label={`Agregar una unidad de ${part.descripcion}`} onClick={() => setQuantity(part.partId, part.cantidad + 1)}>
                  <Plus aria-hidden className="size-4" />
                </IconButton>
              </span>
              <span className="w-24 text-right tabular-nums">{money(part.precio * part.cantidad)}</span>
              <IconButton label={`Quitar ${part.descripcion}`} onClick={() => onChange(picked.filter(({ partId }) => partId !== part.partId))}>
                <Trash2 aria-hidden className="size-4" />
              </IconButton>
            </li>
          ))}
          <li className="flex justify-between px-3 py-2 font-semibold"><span>Total en repuestos</span><span className="tabular-nums">{money(total)}</span></li>
        </ul>
      )}
      <label htmlFor={searchId} className="sr-only">Buscar un repuesto</label>
      <input id={searchId} type="search" className="control" placeholder="Busca por nombre o código" value={search}
        onChange={(event) => setSearch(event.target.value)}
        onKeyDown={(event) => {
          // Enter aquí busca; no debe enviar el formulario a medio llenar.
          if (event.key === 'Enter') event.preventDefault();
        }} />
      {term && search && (
        <div className="mt-2 rounded-control border border-line">
          <Load resource={results}>
            {({ items }) => items.length === 0 ? (
              <p className="px-3 py-3 text-steel">No hay repuestos con ese nombre.</p>
            ) : (
              <ul className="divide-y divide-line">
                {items.map((part) => (
                  <li key={part.id}>
                    <button type="button" disabled={part.stockActual === 0} onClick={() => add(part)}
                      className="flex w-full items-center justify-between gap-4 px-3 py-2 text-left enabled:hover:bg-floor disabled:text-steel">
                      <span>
                        {part.descripcion}
                        <span className="block text-sm text-steel">{part.codigo}, {part.stockActual === 0 ? 'agotado' : `quedan ${part.stockActual}`}</span>
                      </span>
                      <span className="tabular-nums">{money(part.precioUnitario)}</span>
                    </button>
                  </li>
                ))}
              </ul>
            )}
          </Load>
        </div>
      )}
    </fieldset>
  );
}

function IconButton({ label, ...props }: { label: string; disabled?: boolean; onClick: () => void; children: React.ReactNode }) {
  return (
    <button type="button" aria-label={label} {...props}
      className="flex size-9 items-center justify-center rounded-control enabled:hover:bg-floor disabled:opacity-40" />
  );
}
