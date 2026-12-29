import { useEffect, type ReactNode } from 'react';
import { BrandPlate } from './Plate';

/** Pantalla de entrada: la vía a un lado y el formulario al otro. */
export function AuthScreen({ title, children }: { title: string; children: ReactNode }) {
  useEffect(() => {
    document.title = `${title} | AutoTallerManager`;
  }, [title]);

  return (
    <div className="grid min-h-dvh lg:grid-cols-[1fr_minmax(26rem,34rem)]">
      <header className="relative flex flex-col items-center justify-center gap-4 overflow-hidden bg-ink px-6 py-8 lg:gap-8 text-white lg:py-0">
        <div aria-hidden className="absolute inset-y-0 left-1/2 w-2 -translate-x-1/2 bg-[repeating-linear-gradient(180deg,var(--color-plate)_0_56px,transparent_56px_104px)] opacity-25" />
        <div className="relative"><BrandPlate large /></div>
        <p className="relative max-w-sm bg-ink py-2 text-center text-lg text-balance">El trabajo de un taller de carros, de la cita a la factura.</p>
      </header>
      <main className="flex items-center bg-paper px-5 py-10 sm:px-12">
        <div className="mx-auto w-full max-w-md">
          <h1 className="mb-6 font-plate text-4xl font-semibold">{title}</h1>
          {children}
        </div>
      </main>
    </div>
  );
}
