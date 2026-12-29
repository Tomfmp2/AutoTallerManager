import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Button } from '../components/Button';
import { Load } from '../components/Feedback';
import { Page } from '../components/Page';
import { NewOrderDialog } from '../components/NewOrderDialog';
import type { ReceptionStats } from '../lib/types';
import { useApi } from '../lib/useApi';

const POLL_MS = 30_000;

export function ReceptionHome() {
  const [scheduling, setScheduling] = useState(false);
  return (
    <Page title="Hoy en el taller" actions={<Button onClick={() => setScheduling(true)}>Agendar cita</Button>}>
      <ReceptionTasks />
      {scheduling && <NewOrderDialog onClose={() => setScheduling(false)} />}
    </Page>
  );
}

/** Lo que recepción tiene pendiente, con el enlace a las órdenes de cada grupo. */
export function ReceptionTasks() {
  const stats = useApi<ReceptionStats>('recepcion/resumen', { pollMs: POLL_MS });
  return (
    <Load resource={stats}>
      {(data) => (
        <div className="space-y-8">
          <TaskList title="Te toca a ti" tasks={[
            { count: data.toInvoice, one: 'diagnóstico por facturar', many: 'diagnósticos por facturar', stage: 'facturar' },
            { count: data.toCollect, one: 'factura por cobrar', many: 'facturas por cobrar', stage: 'cobrar' },
            { count: data.toDeliver, one: 'vehículo por entregar', many: 'vehículos por entregar', stage: 'entregar' },
          ]} />
          <TaskList title="En el taller" tasks={[
            { count: data.todayAppointments, one: 'cita para hoy', many: 'citas para hoy', stage: 'citas' },
            { count: data.pendingAppointments, one: 'cita sin confirmar', many: 'citas sin confirmar', stage: 'citas' },
            { count: data.inProgress, one: 'vehículo en reparación', many: 'vehículos en reparación', stage: 'reparacion' },
          ]} />
        </div>
      )}
    </Load>
  );
}

interface Task {
  count: number;
  one: string;
  many: string;
  stage: string;
}

function TaskList({ title, tasks }: { title: string; tasks: Task[] }) {
  return (
    <section>
      <h2 className="mb-3 text-lg font-semibold">{title}</h2>
      <ul className="grid overflow-hidden rounded-panel border border-line bg-paper sm:grid-cols-3 sm:divide-x sm:divide-line max-sm:divide-y max-sm:divide-line">
        {tasks.map(({ count, one, many, stage }) => (
          <li key={many}>
            <Link to={`/ordenes?etapa=${stage}`} className="flex h-full items-baseline gap-3 px-5 py-4 hover:bg-floor">
              <span className={`font-plate text-4xl font-semibold tabular-nums ${count === 0 ? 'text-steel' : ''}`}>{count}</span>
              <span className={count === 0 ? 'text-steel' : ''}>{count === 1 ? one : many}</span>
            </Link>
          </li>
        ))}
      </ul>
    </section>
  );
}
