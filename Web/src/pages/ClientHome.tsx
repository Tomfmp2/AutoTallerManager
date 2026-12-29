import { useState } from 'react';
import { Button, ButtonLink } from '../components/Button';
import { FormDialog } from '../components/Dialog';
import { Alert, Empty, Load } from '../components/Feedback';
import { SelectField } from '../components/Field';
import { InvoiceView } from '../components/InvoiceView';
import { AppointmentFields, readAppointment } from '../components/AppointmentFields';
import { OrderHeading } from '../components/OrderCard';
import { Page, Panel } from '../components/Page';
import { ReasonDialog } from '../components/ReasonDialog';
import { ReportsOf } from '../components/ReportsOf';
import { Route } from '../components/Status';
import { send } from '../lib/api';
import { readForm } from '../lib/form';
import { dateTime } from '../lib/format';
import { isClosed, orderStatuses } from '../lib/orders';
import { useSession } from '../lib/session';
import type { Invoice, Order, OwnVehicle } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';

const POLL_MS = 30_000;

export function ClientHome() {
  const { nombre } = useSession();
  const orders = useApi<Order[]>('cliente/ordenes', { pollMs: POLL_MS });
  const invoices = useApi<Invoice[]>('cliente/facturas', { pollMs: POLL_MS });
  const vehicles = useApi<OwnVehicle[]>('cliente/vehiculos');
  const [scheduling, setScheduling] = useState(false);

  const reload = () => {
    orders.reload();
    invoices.reload();
    vehicles.reload();
  };
  const hasVehicles = (vehicles.data?.length ?? 0) > 0;

  return (
    <Page title={`Hola, ${nombre.split(' ')[0]}`} intro="Aquí sigues el trabajo de tu carro, parada por parada."
      actions={hasVehicles && <Button onClick={() => setScheduling(true)}>Pedir cita</Button>}>
      <Load resource={orders}>
        {(list) => {
          const active = list.filter(({ estado }) => !isClosed(estado));
          if (active.length === 0)
            return (
              <Panel>
                {hasVehicles ? (
                  <Empty title="No tienes ningún carro en el taller"><p>Pide una cita y aquí verás cómo avanza.</p></Empty>
                ) : (
                  <Empty title="Registra tu carro para pedir la primera cita">
                    <ButtonLink to="/mis-vehiculos" className="mt-4">Registrar mi carro</ButtonLink>
                  </Empty>
                )}
              </Panel>
            );
          return (
            <ul className="space-y-6">
              {active.map((order) => (
                <li key={order.id}>
                  <ActiveOrder order={order} invoice={invoices.data?.find(({ id }) => id === order.facturaId)} onChange={reload} />
                </li>
              ))}
            </ul>
          );
        }}
      </Load>
      {scheduling && <AppointmentDialog vehicles={vehicles.data ?? []} onClose={() => setScheduling(false)} onDone={reload} />}
    </Page>
  );
}

function ActiveOrder({ order, invoice, onChange }: { order: Order; invoice?: Invoice; onChange: () => void }) {
  const mustDecide = order.estado === 'EsperandoAprobacionCliente';
  const showsDate = order.estado === 'Pendiente' || order.estado === 'Programada';
  return (
    <Panel>
      <OrderHeading order={order} />
      <div className="mt-5"><Route status={order.estado} /></div>
      <p className="mt-5 text-lg">{orderStatuses[order.estado].owner}</p>
      {showsDate && order.fechaProgramada && <p>Cita: <strong className="font-semibold">{dateTime(order.fechaProgramada)}</strong></p>}
      {order.estado === 'EnProceso' && order.fechaEntregaEstimada && (
        <p>Entrega estimada: <strong className="font-semibold">{dateTime(order.fechaEntregaEstimada)}</strong></p>
      )}
      {invoice && (
        <div className="mt-5 border-t border-line pt-5">
          <InvoiceView invoice={invoice} />
          {mustDecide && <Decision invoice={invoice} onChange={onChange} />}
        </div>
      )}
      <div className="mt-5 border-t border-line pt-4"><ReportsOf path={`cliente/ordenes/${order.id}/informes`} /></div>
    </Panel>
  );
}

function Decision({ invoice, onChange }: { invoice: Invoice; onChange: () => void }) {
  const { run, busy, error } = useAction();
  const [rejecting, setRejecting] = useState(false);

  const approve = async () => {
    await run(() => send('POST', `cliente/facturas/${invoice.id}/aprobar`), 'Aprobaste la factura');
    onChange();
  };

  return (
    <div className="mt-5 space-y-3">
      {error && <Alert>{error}</Alert>}
      <div className="flex flex-wrap justify-end gap-2">
        <Button variant="danger" onClick={() => setRejecting(true)}>Rechazar</Button>
        <Button busy={busy} busyText="Aprobando" onClick={approve}>Aprobar factura</Button>
      </div>
      {rejecting && (
        <ReasonDialog title="Rechazar la factura" submitText="Rechazar factura" done="Rechazaste la factura"
          hint="El jefe de taller lo lee y prepara otra propuesta."
          onReason={(reason) => send('POST', `cliente/facturas/${invoice.id}/rechazar`, { reason })}
          onClose={() => {
            setRejecting(false);
            onChange();
          }} />
      )}
    </div>
  );
}

function AppointmentDialog({ vehicles, onClose, onDone }: { vehicles: OwnVehicle[]; onClose: () => void; onDone: () => void }) {
  const { run, busy, error } = useAction();
  const free = vehicles.filter(({ estadoOrdenActiva }) => estadoOrdenActiva === null);
  return (
    <FormDialog title="Pedir una cita" submitText="Pedir cita" busy={busy} error={error} onClose={onClose}
      onSubmit={async (event) => {
        const form = readForm(event);
        const appointment = { ...readAppointment(form), vehicleId: form.number('vehicleId'), observations: form.optional('notes') };
        if (await run(() => send('POST', 'cliente/citas', appointment), 'Pediste la cita. Te avisaremos cuando se confirme.')) {
          onDone();
          onClose();
        }
      }}>
      <SelectField label="Vehículo" name="vehicleId" defaultValue={free.length === 1 ? free[0]?.id : ''}
        hint={free.length < vehicles.length ? 'Los que ya tienen una orden abierta no aparecen.' : undefined}>
        <option value="">Elige el vehículo</option>
        {free.map(({ id, placa, marca, modelo }) => <option key={id} value={id}>{placa ?? 'Sin placa'}, {marca} {modelo}</option>)}
      </SelectField>
      <AppointmentFields />
    </FormDialog>
  );
}
