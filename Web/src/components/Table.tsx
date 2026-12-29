import type { ReactNode } from 'react';
import type { Page } from '../lib/types';
import { Button } from './Button';

export interface Column<T> {
  /** Sin título la celda va sola en el teléfono, como encabezado de la ficha. */
  title?: string;
  /** Nombre para lectores de pantalla cuando la columna no lleva título a la vista. */
  name?: string;
  align?: 'right';
  cell: (row: T) => ReactNode;
}

export function Table<T extends { id: number }>({ caption, columns, rows }: { caption: string; columns: Column<T>[]; rows: T[] }) {
  return (
    <div className="stack-table overflow-x-auto rounded-panel border border-line bg-paper">
      <table className="w-full text-left">
        <caption className="sr-only">{caption}</caption>
        <thead className="border-b border-line text-sm text-steel">
          <tr>
            {columns.map((column, index) => (
              <th key={index} scope="col" className={`px-4 py-3 font-medium ${column.align === 'right' ? 'text-right' : ''}`}>
                {column.title ?? <span className="sr-only">{column.name}</span>}
              </th>
            ))}
          </tr>
        </thead>
        <tbody className="divide-y divide-line">
          {rows.map((row) => (
            <tr key={row.id}>
              {columns.map((column, index) => (
                <td key={index} data-label={column.title}
                  className={`px-4 py-3 align-middle ${column.align === 'right' ? 'text-right tabular-nums' : ''}`}>
                  {column.cell(row)}
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export function Pager({ page, onPage }: { page: Page<unknown>; onPage: (pageNumber: number) => void }) {
  if (page.totalPages <= 1) return null;
  return (
    <nav aria-label="Páginas" className="mt-4 flex items-center justify-between gap-4">
      <p className="text-steel">Página {page.pageNumber} de {page.totalPages}, {page.totalCount} en total</p>
      <div className="flex gap-2">
        <Button variant="secondary" disabled={page.pageNumber <= 1} onClick={() => onPage(page.pageNumber - 1)}>Anterior</Button>
        <Button variant="secondary" disabled={page.pageNumber >= page.totalPages} onClick={() => onPage(page.pageNumber + 1)}>Siguiente</Button>
      </div>
    </nav>
  );
}
