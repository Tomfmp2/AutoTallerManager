import { useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { Button } from '../components/Button';
import { Alert, Empty, Load } from '../components/Feedback';
import { SelectField, TextArea, TextField } from '../components/Field';
import { OrderDesk, OrderHeading, OrderLinks } from '../components/OrderCard';
import { Page, Panel } from '../components/Page';
import { PartsPicker, type PickedPart } from '../components/PartsPicker';
import { ReasonDialog } from '../components/ReasonDialog';
import { Reports } from '../components/Reports';
import { Route } from '../components/Status';
import { send, withQuery } from '../lib/api';
import { readForm } from '../lib/form';
import type { Mechanic, Order, Page as PageOf, Report } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';

const POLL_MS = 30_000;

/** Bandeja del jefe de taller: asigna mecánico a las citas y aprueba los diagnósticos. */
export function Reviews() {
  const { id } = useParams();
  const orders = useApi<PageOf<Order>>(withQuery('ordenes', { estados: ['Pendiente', 'EnRevision'], pageSize: 100 }), { pollMs: POLL_MS });
  return (
    <Page title="Revisiones" intro={id && <Link to="/revisiones" className="font-medium text-action lg:hidden">Volver a la lista</Link>}>
      <Load resource={orders}>
        {({ items }) => {
          if (items.length === 0) return <Panel><Empty title="No hay nada por revisar"><p>Aquí llegan las citas sin mecánico y los diagnósticos por aprobar.</p></Empty></Panel>;
          const selected = items.find((order) => String(order.id) === id);
          const group = (title: string, status: Order['estado']) => {
            const list = items.filter(({ estado }) => estado === status);
            return (
              <section>
                <h2 className="mb-2 font-semibold">{title}</h2>
                {list.length === 0 ? <p className="text-steel">Ninguno.</p> : <OrderLinks orders={list} to={(order) => `/revisiones/${order.id}`} />}
              </section>
            );
          };
          return (
            <OrderDesk showDetail={id !== undefined}
              list={<div className="space-y-6">{group('Diagnósticos por aprobar', 'EnRevision')}{group('Citas sin mecánico', 'Pendiente')}</div>}
              detail={selected ? <Review key={`${selected.id}-${selected.estado}`} order={selected} onChange={orders.reload} /> : (
                <Panel><Empty title={id ? 'Esa orden ya salió de tu lista' : 'Elige un vehículo de la lista'} /></Panel>
              )} />
          );
        }}
      </Load>
    </Page>
  );
}

function Review({ order, onChange }: { order: Order; onChange: () => void }) {
  const reports = useApi<Report[]>(`ordenes/${order.id}/informes`);
  const mechanics = useApi<Mechanic[]>('jefe-taller/mecanicos');
  const [rejecting, setRejecting] = useState(false);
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
      </Panel>
      <Load resource={mechanics}>
        {(list) => order.estado === 'Pendiente' ? (
          <AssignForm order={order} mechanics={list} onChange={onChange} />
        ) : (
          <Load resource={reports}>{(done) => <DiagnosisForm order={order} mechanics={list} reports={done} onChange={onChange} />}</Load>
        )}
      </Load>
      {order.estado === 'EnRevision' && (
        <Panel title="Informes"><Load resource={reports}>{(list) => <Reports reports={list} />}</Load></Panel>
      )}
      <Button variant="danger" onClick={() => setRejecting(true)}>No atender este vehículo</Button>
      {rejecting && (
        <ReasonDialog title="No atender este vehículo" submitText="Cancelar orden" done="Orden cancelada"
          hint="El cliente recibe un aviso con este motivo. La orden no se puede reabrir."
          onReason={(reason) => send('POST', `jefe-taller/ordenes/${order.id}/rechazar`, { reason })}
          onClose={() => {
            setRejecting(false);
            onChange();
          }} />
      )}
    </div>
  );
}

function MechanicSelect({ name, mechanics, defaultValue }: { name: string; mechanics: Mechanic[]; defaultValue?: number | null }) {
  return (
    <SelectField label="Mecánico" name={name} defaultValue={defaultValue ?? ''}>
      <option value="">Elige el mecánico</option>
      {mechanics.map(({ id, nombre, ordenesActivas }) => (
        <option key={id} value={id}>{nombre} ({ordenesActivas === 1 ? '1 orden abierta' : `${ordenesActivas} órdenes abiertas`})</option>
      ))}
    </SelectField>
  );
}

function AssignForm({ order, mechanics, onChange }: { order: Order; mechanics: Mechanic[]; onChange: () => void }) {
  const { run, busy, error } = useAction();
  return (
    <Panel title="Asignar mecánico">
      <form className="space-y-4" onSubmit={async (event) => {
        const mechanicId = readForm(event).number('mechanicId');
        await run(() => send('POST', `jefe-taller/ordenes/${order.id}/asignar`, { mechanicId }), 'Cita confirmada');
        onChange();
      }}>
        <p>La cita queda confirmada: se avisa al cliente y al mecánico.</p>
        <MechanicSelect name="mechanicId" mechanics={mechanics} />
        {error && <Alert>{error}</Alert>}
        <Button type="submit" busy={busy} busyText="Confirmando">Asignar y confirmar cita</Button>
      </form>
    </Panel>
  );
}

function DiagnosisForm({ order, mechanics, reports, onChange }: {
  order: Order;
  mechanics: Mechanic[];
  reports: Report[];
  onChange: () => void;
}) {
  const { run, busy, error } = useAction();
  // Parte de lo que escribió el mecánico; el jefe corrige lo que haga falta.
  const latest = reports.findLast(({ esDiagnostico }) => esDiagnostico);
  const [parts, setParts] = useState<PickedPart[]>(
    () => latest?.repuestos.map(({ partId, descripcion, cantidad, precioUnitario }) => ({ partId, descripcion, cantidad, precio: precioUnitario })) ?? [],
  );
  return (
    <Panel title="Aprobar el diagnóstico">
      <form className="space-y-4" onSubmit={async (event) => {
        const form = readForm(event);
        const body = {
          assignedMechanicId: form.number('assignedMechanicId'),
          estimatedDurationHours: form.number('estimatedDurationHours'),
          diagnosticNotes: form.text('diagnosticNotes'),
          requiredParts: parts.map(({ partId, cantidad }) => ({ partId, quantity: cantidad })),
        };
        if (await run(() => send('POST', `jefe-taller/ordenes/${order.id}/diagnostico`, body), 'Diagnóstico aprobado')) onChange();
      }}>
        <TextArea label="Diagnóstico" name="diagnosticNotes" rows={4} maxLength={2000} defaultValue={latest?.texto} hint="Queda en la historia del vehículo y lo lee el cliente." />
        <div className="grid gap-4 sm:grid-cols-2">
          <MechanicSelect name="assignedMechanicId" mechanics={mechanics} defaultValue={order.mecanicoId} />
          <TextField label="Horas de trabajo" name="estimatedDurationHours" type="number" min={1} max={200} defaultValue={latest?.horasEstimadas ?? undefined} />
        </div>
        <PartsPicker picked={parts} onChange={setParts} />
        {error && <Alert>{error}</Alert>}
        <Button type="submit" busy={busy} busyText="Aprobando">Aprobar diagnóstico</Button>
      </form>
    </Panel>
  );
}
