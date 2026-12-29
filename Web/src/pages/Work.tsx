import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { Button } from '../components/Button';
import { FormDialog } from '../components/Dialog';
import { Alert, Empty, Load } from '../components/Feedback';
import { TextArea, TextField } from '../components/Field';
import { OrderDesk, OrderHeading, OrderLinks } from '../components/OrderCard';
import { Page, Panel } from '../components/Page';
import { PartsPicker, type PickedPart } from '../components/PartsPicker';
import { Reports } from '../components/Reports';
import { Route } from '../components/Status';
import { send, withQuery } from '../lib/api';
import { readForm } from '../lib/form';
import { dateTime, elapsed } from '../lib/format';
import { orderStatuses, type OrderStatus } from '../lib/orders';
import type { Order, Page as PageOf, Report } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';

const POLL_MS = 30_000;

const openStatuses: OrderStatus[] = [
  'Programada', 'EnRevision', 'DiagnosticoCompletado', 'EsperandoAprobacionCliente', 'EsperandoPago', 'EnProceso', 'Completada',
];

/** Lo que el mecánico puede hacer ya: diagnosticar o reparar. */
const needsMechanic = ({ estado }: Order) => estado === 'Programada' || estado === 'EnProceso';

export function Work() {
  const { id } = useParams();
  const orders = useApi<PageOf<Order>>(withQuery('mecanico/ordenes', { estados: openStatuses, pageSize: 100 }), { pollMs: POLL_MS });
  return (
    <Page title="Mi trabajo" intro={id && <Link to="/trabajo" className="font-medium text-action lg:hidden">Volver a la lista</Link>}>
      <Load resource={orders}>
        {({ items }) => {
          if (items.length === 0) return <Panel><Empty title="No tienes vehículos asignados"><p>Cuando el jefe de taller te asigne uno, aparecerá aquí.</p></Empty></Panel>;
          const mine = items.filter(needsMechanic);
          const waiting = items.filter((order) => !needsMechanic(order));
          const selected = items.find((order) => String(order.id) === id);
          return (
            <OrderDesk showDetail={id !== undefined}
              list={
                <div className="space-y-6">
                  <OrderGroup title="Te toca a ti" empty="Nada por ahora." orders={mine} />
                  <OrderGroup title="Esperan a otra persona" empty="Ninguno." orders={waiting} />
                </div>
              }
              detail={selected ? <Worksheet key={`${selected.id}-${selected.estado}`} order={selected} onChange={orders.reload} /> : (
                <Panel><Empty title={id ? 'Esa orden ya no está en tu lista' : 'Elige un vehículo de la lista'} /></Panel>
              )} />
          );
        }}
      </Load>
    </Page>
  );
}

function OrderGroup({ title, empty, orders }: { title: string; empty: string; orders: Order[] }) {
  return (
    <section>
      <h2 className="mb-2 font-semibold">{title}</h2>
      {orders.length === 0 ? <p className="text-steel">{empty}</p> : <OrderLinks orders={orders} to={(order) => `/trabajo/${order.id}`} />}
    </section>
  );
}

function Worksheet({ order, onChange }: { order: Order; onChange: () => void }) {
  const reports = useApi<Report[]>(`ordenes/${order.id}/informes`);
  const reload = () => {
    reports.reload();
    onChange();
  };
  return (
    <div className="space-y-6">
      <Panel>
        <OrderHeading order={order} />
        <div className="mt-6"><Route status={order.estado} /></div>
        {order.descripcion && (
          <div className="mt-5">
            <h2 className="text-sm text-steel">Notas de la orden</h2>
            <p className="max-w-prose whitespace-pre-line">{order.descripcion}</p>
          </div>
        )}
        {order.repuestos.length > 0 && (
          <div className="mt-5">
            <h2 className="text-sm text-steel">Repuestos aprobados</h2>
            <ul>{order.repuestos.map((part) => <li key={part.partId}>{part.cantidad} × {part.descripcion} <span className="text-steel">{part.codigo}</span></li>)}</ul>
          </div>
        )}
      </Panel>
      <Task order={order} onChange={reload} />
      <Panel title="Informes"><Load resource={reports}>{(list) => <Reports reports={list} />}</Load></Panel>
    </div>
  );
}

function Task({ order, onChange }: { order: Order; onChange: () => void }) {
  if (order.estado === 'Programada') return <DiagnosisForm order={order} onChange={onChange} />;
  if (order.estado === 'EnProceso' && order.fechaInicio) return <Repair order={order} startedAt={order.fechaInicio} onChange={onChange} />;
  if (order.estado === 'EnProceso') return <StartRepair order={order} onChange={onChange} />;
  return <Panel><p className="text-lg">{orderStatuses[order.estado].staff}</p></Panel>;
}

function DiagnosisForm({ order, onChange }: { order: Order; onChange: () => void }) {
  const { run, busy, error } = useAction();
  const [parts, setParts] = useState<PickedPart[]>([]);
  return (
    <Panel title="Diagnóstico">
      <form className="space-y-4" onSubmit={async (event) => {
        const form = readForm(event);
        const body = {
          diagnosticText: form.text('diagnosticText'),
          estimatedHours: form.number('estimatedHours'),
          parts: parts.map(({ partId, cantidad }) => ({ partId, quantity: cantidad })),
        };
        if (await run(() => send('POST', `mecanico/ordenes/${order.id}/diagnostico`, body), 'Diagnóstico enviado al jefe de taller')) onChange();
      }}>
        <TextArea label="Qué encontraste" name="diagnosticText" rows={4} maxLength={2000} placeholder="Pastillas delanteras gastadas y discos con surcos" />
        <TextField label="Horas de trabajo" name="estimatedHours" type="number" min={1} max={200} className="sm:max-w-48" />
        <PartsPicker picked={parts} onChange={setParts} />
        {error && <Alert>{error}</Alert>}
        <Button type="submit" busy={busy} busyText="Enviando">Enviar diagnóstico</Button>
      </form>
    </Panel>
  );
}

function StartRepair({ order, onChange }: { order: Order; onChange: () => void }) {
  const { run, busy, error } = useAction();
  return (
    <Panel title="Reparación">
      <p className="mb-4">El pago está registrado. Al empezar, el cliente recibe un aviso y corre el tiempo estimado.</p>
      {error && <div className="mb-4"><Alert>{error}</Alert></div>}
      <Button busy={busy} busyText="Empezando" onClick={async () => {
        await run(() => send('POST', `mecanico/ordenes/${order.id}/iniciar`), 'Empezaste la reparación');
        onChange();
      }}>Empezar reparación</Button>
    </Panel>
  );
}

function Repair({ order, startedAt, onChange }: { order: Order; startedAt: string; onChange: () => void }) {
  const [dialog, setDialog] = useState<'progress' | 'time' | 'finish'>();
  const now = useNow();
  const isLate = order.fechaEntregaEstimada !== null && now > new Date(order.fechaEntregaEstimada).getTime();
  const close = () => setDialog(undefined);
  return (
    <Panel title="Reparación">
      <p className="text-lg">Llevas <strong className="font-semibold">{elapsed(startedAt, now)}</strong> con este vehículo.</p>
      {order.fechaEntregaEstimada && (
        <p className={isLate ? 'mt-1 font-medium text-stop' : 'mt-1 text-steel'}>
          {isLate ? 'La entrega estimada ya pasó' : 'Entrega estimada'}: {dateTime(order.fechaEntregaEstimada)}
        </p>
      )}
      <div className="mt-5 flex flex-wrap gap-2">
        <Button onClick={() => setDialog('finish')}>Terminar reparación</Button>
        <Button variant="secondary" onClick={() => setDialog('progress')}>Escribir un avance</Button>
        <Button variant="secondary" onClick={() => setDialog('time')}>Pedir más tiempo</Button>
      </div>
      {dialog === 'progress' && (
        <WorkDialog title="Escribir un avance" submitText="Guardar avance" done="Avance guardado" onClose={close} onChange={onChange}
          onSend={(form) => send('POST', `mecanico/ordenes/${order.id}/avance`, { reportText: form.text('text') })}>
          <TextArea label="Qué llevas hecho" name="text" maxLength={2000} hint="El cliente lo ve en su cuenta." />
        </WorkDialog>
      )}
      {dialog === 'time' && (
        <WorkDialog title="Pedir más tiempo" submitText="Cambiar la entrega" done="Entrega aplazada" onClose={close} onChange={onChange}
          onSend={(form) => send('POST', `mecanico/ordenes/${order.id}/mas-tiempo`, { extraHours: form.number('hours'), reason: form.text('text') })}>
          <TextField label="Horas de más" name="hours" type="number" min={1} max={200} step={1} />
          <TextArea label="Motivo" name="text" maxLength={500} hint="El cliente recibe un aviso con este motivo." />
        </WorkDialog>
      )}
      {dialog === 'finish' && (
        <WorkDialog title="Terminar la reparación" submitText="Terminar reparación" done="Reparación terminada" onClose={close} onChange={onChange}
          onSend={(form) => send('POST', `mecanico/ordenes/${order.id}/terminar`, { finalReport: form.text('text') })}>
          <TextArea label="Informe final" name="text" rows={4} maxLength={2000} hint="Qué se cambió y qué debe cuidar el dueño." />
        </WorkDialog>
      )}
    </Panel>
  );
}

function WorkDialog({ title, submitText, done, onSend, onChange, onClose, children }: {
  title: string;
  submitText: string;
  done: string;
  onSend: (form: ReturnType<typeof readForm>) => Promise<void>;
  onChange: () => void;
  onClose: () => void;
  children: React.ReactNode;
}) {
  const { run, busy, error } = useAction();
  return (
    <FormDialog title={title} submitText={submitText} busy={busy} error={error} onClose={onClose}
      onSubmit={async (event) => {
        const form = readForm(event);
        if (await run(() => onSend(form), done)) {
          onClose();
          onChange();
        }
      }}>
      {children}
    </FormDialog>
  );
}

function useNow(intervalMs = 30_000): number {
  const [now, setNow] = useState(() => Date.now());
  useEffect(() => {
    const timer = setInterval(() => setNow(Date.now()), intervalMs);
    return () => clearInterval(timer);
  }, [intervalMs]);
  return now;
}
