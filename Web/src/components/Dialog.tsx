import { X } from 'lucide-react';
import { useEffect, useId, useRef, type FormEvent, type ReactNode } from 'react';
import { Alert } from './Feedback';
import { Button } from './Button';

interface DialogProps {
  title: string;
  onClose: () => void;
  children: ReactNode;
}

/** Ventana sobre la página. Usa <dialog>: el navegador atrapa el foco y la cierra con Escape. */
export function Dialog({ title, onClose, children }: DialogProps) {
  const ref = useRef<HTMLDialogElement>(null);
  const titleId = useId();

  useEffect(() => {
    const dialog = ref.current;
    if (!dialog) return;
    dialog.showModal();
    return () => dialog.close();
  }, []);

  return (
    <dialog ref={ref} aria-labelledby={titleId}
      onCancel={(event) => {
        event.preventDefault();
        onClose();
      }}
      className="m-auto max-h-[calc(100dvh-2rem)] w-[min(36rem,calc(100vw-2rem))] overflow-y-auto rounded-panel bg-paper p-0 text-ink">
      <div className="sticky top-0 z-10 flex items-center justify-between gap-4 border-b border-line bg-paper px-5 py-4">
        <h2 id={titleId} className="text-xl font-semibold">{title}</h2>
        <button type="button" onClick={onClose} aria-label="Cerrar" className="rounded-control p-2 hover:bg-floor">
          <X aria-hidden className="size-5" />
        </button>
      </div>
      <div className="p-5">{children}</div>
    </dialog>
  );
}

interface FormDialogProps extends DialogProps {
  onSubmit: (event: FormEvent<HTMLFormElement>) => void;
  submitText: string;
  busy: boolean;
  error?: string;
  danger?: boolean;
}

export function FormDialog({ onSubmit, submitText, busy, error, danger = false, children, ...dialog }: FormDialogProps) {
  return (
    <Dialog {...dialog}>
      <form onSubmit={onSubmit} className="space-y-4">
        {children}
        {error && <Alert>{error}</Alert>}
        <div className="flex flex-wrap justify-end gap-2 pt-2">
          <Button variant="secondary" onClick={dialog.onClose}>Volver</Button>
          <Button type="submit" variant={danger ? 'danger' : 'primary'} busy={busy} busyText="Guardando">{submitText}</Button>
        </div>
      </form>
    </Dialog>
  );
}
