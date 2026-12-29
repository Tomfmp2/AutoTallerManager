import { useState } from 'react';
import type { Report } from '../lib/types';
import { useApi } from '../lib/useApi';
import { Load } from './Feedback';
import { Reports } from './Reports';

/** Informes de una orden plegados: solo se piden al abrirlos. */
export function ReportsOf({ path }: { path: string }) {
  const [open, setOpen] = useState(false);
  const reports = useApi<Report[]>(open ? path : null);
  return (
    <details onToggle={(event) => setOpen(event.currentTarget.open)}>
      <summary className="w-fit rounded-control font-medium text-action underline-offset-4 hover:underline">Informes del mecánico</summary>
      <div className="mt-4"><Load resource={reports}>{(list) => <Reports reports={list} />}</Load></div>
    </details>
  );
}
