import { dateTime, hours } from '../lib/format';
import type { Report } from '../lib/types';
import { Badge } from './Status';

export function Reports({ reports }: { reports: Report[] }) {
  if (reports.length === 0) return <p className="text-steel">Todavía no hay informes del mecánico.</p>;
  return (
    <ol className="divide-y divide-line">
      {reports.map((report) => (
        <li key={report.id} className="py-4 first:pt-0 last:pb-0">
          <p className="flex flex-wrap items-center gap-x-3 gap-y-1 text-sm text-steel">
            {report.esDiagnostico && <Badge tone="info">Diagnóstico</Badge>}
            <span>{dateTime(report.fecha)}</span>
            {report.autor && <span>{report.autor}</span>}
          </p>
          <p className="mt-1 max-w-prose whitespace-pre-line">{report.texto}</p>
          {report.horasEstimadas !== null && report.horasEstimadas > 0 && (
            <p className="mt-1 text-sm">Tiempo estimado: {hours(report.horasEstimadas)}</p>
          )}
          {report.repuestos.length > 0 && (
            <p className="mt-1 text-sm">
              Repuestos: {report.repuestos.map((part) => `${part.cantidad} × ${part.descripcion}`).join(', ')}
            </p>
          )}
        </li>
      ))}
    </ol>
  );
}
