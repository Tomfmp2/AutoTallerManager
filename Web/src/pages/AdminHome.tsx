import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Load } from '../components/Feedback';
import { Page, Panel } from '../components/Page';
import { Tabs } from '../components/Tabs';
import { money, number } from '../lib/format';
import type { AdminStats, ChartPoint } from '../lib/types';
import { useApi } from '../lib/useApi';
import { ReceptionTasks } from './ReceptionHome';

type Period = 'day' | 'week' | 'month' | 'year';

const periods: { id: Period; label: string }[] = [
  { id: 'day', label: 'Esta semana' },
  { id: 'week', label: 'Este mes' },
  { id: 'month', label: 'Este año' },
  { id: 'year', label: 'Cinco años' },
];

const pointsOf: Record<Period, (stats: AdminStats) => ChartPoint[]> = {
  day: (stats) => stats.appointmentsByDay,
  week: (stats) => stats.appointmentsByWeek,
  month: (stats) => stats.appointmentsByMonth,
  year: (stats) => stats.appointmentsByYear,
};

export function AdminHome() {
  const stats = useApi<AdminStats>('admin/resumen');
  const [period, setPeriod] = useState<Period>('month');
  return (
    <Page title="Resumen">
      <div className="space-y-8">
        <Load resource={stats}>
          {(data) => (
            <div className="space-y-8">
              <dl className="flex flex-wrap items-end gap-x-12 gap-y-4">
                <Figure label="Cobrado en total" value={money(data.totalRevenue)} large />
                <Figure label="Órdenes" value={number(data.totalAppointments)} />
                <Figure label="Vehículos" value={number(data.totalVehicles)} />
                <Figure label="Cuentas" value={number(data.totalUsers)} />
              </dl>
              {data.partsBelowMinimum > 0 && (
                <p className="rounded-control bg-wait-soft px-4 py-3 text-wait">
                  {data.partsBelowMinimum === 1 ? 'Hay 1 repuesto por pedir.' : `Hay ${data.partsBelowMinimum} repuestos por pedir.`}{' '}
                  <Link to="/repuestos?bajo-minimo=1" className="font-medium underline underline-offset-4">Ver cuáles</Link>
                </p>
              )}
              <Panel title="Citas agendadas" actions={<Tabs label="Periodo" options={periods} value={period} onChange={setPeriod} />}>
                <Appointments points={pointsOf[period](data)} />
              </Panel>
            </div>
          )}
        </Load>
        <ReceptionTasks />
      </div>
    </Page>
  );
}

function Figure({ label, value, large = false }: { label: string; value: string; large?: boolean }) {
  return (
    <div>
      <dt className="text-steel">{label}</dt>
      <dd className={`font-plate font-semibold tabular-nums ${large ? 'text-5xl' : 'text-3xl'}`}>{value}</dd>
    </div>
  );
}

/** Barras con su número encima: se leen sin ejes ni ratón. */
function Appointments({ points }: { points: ChartPoint[] }) {
  const highest = Math.max(1, ...points.map(({ value }) => value));
  return (
    <ol className="flex h-64">
      {points.map(({ name, value }) => (
        <li key={name} className="flex min-w-0 flex-1 flex-col items-center">
          <span className="sr-only">{name}: {value}</span>
          <div aria-hidden className="flex w-full flex-1 flex-col items-center justify-end border-b border-line px-0.5">
            <span className={`mb-1 text-sm tabular-nums ${value === 0 ? 'text-steel' : 'font-medium'}`}>{value}</span>
            <div className="w-full max-w-9 rounded-t bg-action" style={{ height: `${(value / highest) * 85}%` }} />
          </div>
          <span aria-hidden className="mt-2 text-sm text-steel">{name}</span>
        </li>
      ))}
    </ol>
  );
}
