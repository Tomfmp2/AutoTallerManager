import type { ReactNode } from 'react';
import type { Resource } from '../lib/useApi';
import { Button } from './Button';

export function Alert({ children }: { children: ReactNode }) {
  return (
    <p role="alert" className="rounded-control bg-stop-soft px-4 py-3 text-stop">
      {children}
    </p>
  );
}

export function Loading() {
  return (
    <div role="status" className="space-y-3 py-2">
      <span className="sr-only">Cargando</span>
      {['w-full', 'w-5/6', 'w-2/3'].map((width) => (
        <div key={width} className={`h-5 animate-pulse rounded bg-line ${width}`} />
      ))}
    </div>
  );
}

export function Empty({ title, children }: { title: string; children?: ReactNode }) {
  return (
    <div className="px-4 py-10 text-center">
      <p className="text-lg font-medium">{title}</p>
      {children && <div className="mx-auto mt-1 max-w-prose text-steel">{children}</div>}
    </div>
  );
}

/** Muestra la carga y el error de una consulta; el contenido solo cuando hay datos. */
export function Load<T>({ resource, children }: { resource: Resource<T>; children: (data: T) => ReactNode }) {
  const { data, error, loading, stale, reload } = resource;
  if (loading) return <Loading />;
  return (
    <>
      {error && (
        <div className="mb-4 flex flex-wrap items-center gap-3">
          <Alert>{error}</Alert>
          <Button variant="secondary" onClick={reload}>Reintentar</Button>
        </div>
      )}
      {data !== undefined && <div className={stale ? 'opacity-60' : undefined}>{children(data)}</div>}
    </>
  );
}
