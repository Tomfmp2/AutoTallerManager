import { Bell } from 'lucide-react';
import { useEffect, useRef, useState } from 'react';
import { send } from '../lib/api';
import { dateTime } from '../lib/format';
import type { Notification } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';
import { Alert, Empty } from './Feedback';

const POLL_MS = 30_000;

export function Notifications() {
  const { data = [], reload } = useApi<Notification[]>('notificaciones', { pollMs: POLL_MS, keepPrevious: true });
  const { run, busy, error } = useAction();
  const [open, setOpen] = useState(false);
  const box = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (!open) return;
    const close = (event: Event) => {
      const leavesBox = event.target instanceof Node && !box.current?.contains(event.target);
      if (leavesBox || (event instanceof KeyboardEvent && event.key === 'Escape')) setOpen(false);
    };
    document.addEventListener('pointerdown', close);
    document.addEventListener('keydown', close);
    return () => {
      document.removeEventListener('pointerdown', close);
      document.removeEventListener('keydown', close);
    };
  }, [open]);

  const markAsRead = async (items: Notification[]) => {
    await run(() => Promise.all(items.map(({ id }) => send('POST', `notificaciones/${id}/leida`))));
    reload();
  };

  return (
    <div ref={box} className="relative shrink-0">
      <button type="button" onClick={() => setOpen(!open)} aria-expanded={open}
        aria-label={data.length === 0 ? 'Avisos' : `Avisos: ${data.length} sin leer`}
        className="relative flex size-10 items-center justify-center rounded-full border border-line bg-paper hover:bg-floor">
        <Bell aria-hidden className="size-5" />
        {data.length > 0 && (
          <span aria-hidden className="absolute -top-1 -right-1 min-w-5 rounded-full bg-stop px-1 text-center text-xs leading-5 font-semibold text-white">
            {data.length}
          </span>
        )}
      </button>
      {open && (
        <section aria-label="Avisos" className="absolute top-12 right-0 z-20 max-h-96 w-80 max-w-[calc(100vw-2rem)] overflow-y-auto rounded-panel border border-line bg-paper shadow-lg">
          <div className="flex items-center justify-between border-b border-line px-4 py-3">
            <h2 className="font-semibold">Avisos</h2>
            {data.length > 0 && (
              <button type="button" disabled={busy} onClick={() => markAsRead(data)} className="text-sm font-medium text-action hover:underline">
                Marcar como leídos
              </button>
            )}
          </div>
          {error && <Alert>{error}</Alert>}
          {data.length === 0 ? (
            <Empty title="No tienes avisos nuevos" />
          ) : (
            <ul className="divide-y divide-line">
              {data.map((item) => (
                <li key={item.id} className="px-4 py-3">
                  <p className="font-medium">{item.title}</p>
                  <p className="text-sm">{item.message}</p>
                  <p className="mt-1 text-sm text-steel">{dateTime(item.createdAt)}</p>
                </li>
              ))}
            </ul>
          )}
        </section>
      )}
    </div>
  );
}
