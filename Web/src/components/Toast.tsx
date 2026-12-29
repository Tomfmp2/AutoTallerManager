import { createContext, useCallback, useContext, useEffect, useState, type ReactNode } from 'react';

const VISIBLE_MS = 4000;

const ToastContext = createContext<(message: string) => void>(() => undefined);

export const useToast = () => useContext(ToastContext);

/** Aviso breve de que algo salió bien. Los errores se muestran junto a lo que falló. */
export function ToastProvider({ children }: { children: ReactNode }) {
  const [toast, setToast] = useState<{ id: number; message: string }>();
  const notify = useCallback((message: string) => setToast({ id: Date.now(), message }), []);

  useEffect(() => {
    if (!toast) return;
    const timer = setTimeout(() => setToast(undefined), VISIBLE_MS);
    return () => clearTimeout(timer);
  }, [toast]);

  return (
    <ToastContext.Provider value={notify}>
      {children}
      <div role="status" className="pointer-events-none fixed inset-x-0 bottom-6 z-50 flex justify-center px-4">
        {toast && <p className="rounded-control bg-ink px-4 py-3 font-medium text-white shadow-lg">{toast.message}</p>}
      </div>
    </ToastContext.Provider>
  );
}
