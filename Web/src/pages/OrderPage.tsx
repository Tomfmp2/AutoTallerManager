import { useState, type FormEvent } from 'react';
import { Link, useParams } from 'react-router-dom';
import { Button } from '../components/Button';
import { Alert, Load } from '../components/Feedback';
import { SelectField } from '../components/Field';
import { InvoiceView } from '../components/InvoiceView';
import { OrderHeading } from '../components/OrderCard';
import { Facts, Page, Panel } from '../components/Page';
import { ConfirmDialog, ReasonDialog } from '../components/ReasonDialog';
import { Reports } from '../components/Reports';
import { Route } from '../components/Status';
import { send } from '../lib/api';
import { readForm } from '../lib/form';
import { dateTime } from '../lib/format';
import { canCancel, orderStatuses } from '../lib/orders';
import type { Invoice, Option, Order, Report } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';

const POLL_MS = 30_000;
const NO_SHOW_AFTER_MS = 60 * 60 * 1000;

export function OrderPage() {
  const { id } = useParams();
  const order = useApi<Order>(`ordenes/${id}`, { pollMs: POLL_MS });
  const reports = useApi<Report[]>(`ordenes/${id}/informes`);
  // Cada paso de la orden puede cambiar la factura; al incluir el estado en la clave se vuelve a pedir.
  const status = order.data?.estado;
  const title = order.data ? `Orden ${order.data.numeroOrden}` : 'Orden';

  return (
    <Page title={title} intro={<Link to="/ordenes" className="font-medium text-action underline-offset-4 hover:underline">Volver a las órdenes</Link>}>
      <Load resource={order}>
        {(data) => (
          <div className="space-y-6">
            <Panel>
              <OrderHeading order={data} />
              <div className="mt-6"><Route status={data.estado} /></div>
              <NextStep key={status} order={data} onChange={() => {
                order.reload();
                reports.reload();
              }} />
            </Panel>
            <div className="grid items-start gap-6 lg:grid-cols-2">
              <Panel title="Datos">
                <Facts items={[
                  ['Cliente', data.clienteNombre],
                  ['Mecánico', data.mecanicoNombre ?? 'Sin asignar'],
                  ['Cita', data.fechaProgramada && dateTime(data.fechaProgramada)],
                  ['Inicio del trabajo', data.fechaInicio && dateTime(data.fechaInicio)],
                  ['Entrega estimada', data.fechaEntregaEstimada && dateTime(data.fechaEntregaEstimada)],
                  ['Entregado', data.fechaEntrega && dateTime(data.fechaEntrega)],
                ]} />
                {data.descripcion && (
                  <div className="mt-4">
                    <h3 className="text-sm text-steel">Notas</h3>
                    <p className="max-w-prose whitespace-pre-line">{data.descripcion}</p>
                  </div>
                )}
              </Panel>
              <Panel title="Factura">
                {data.facturaId === null ? <p className="text-steel">Se genera cuando el diagnóstico está listo.</p> : <OrderInvoice key={status} orderId={data.id} />}
              </Panel>
            </div>
            <Panel title="Informes del mecánico"><Load resource={reports}>{(list) => <Reports reports={list} />}</Load></Panel>
          </div>
        )}
      </Load>
    </Page>
  );
}

function OrderInvoice({ orderId }: { orderId: number }) {
  const invoice = useApi<Invoice>(`facturas/orden/${orderId}`);
  return <Load resource={invoice}>{(data) => <InvoiceView invoice={data} />}</Load>;
}

type Dialogs = 'cancel' | 'no-show' | 'reject';

function NextStep({ order, onChange }: { order: Order; onChange: () => void }) {
  const { run, busy, error } = useAction();
  const [dialog, setDialog] = useState<Dialogs>();
  const act = async (path: string, done: string, body?: unknown) => {
    await run(() => send('POST', path, body), done);
    onChange();
  };
  const close = () => {
    setDialog(undefined);
    onChange();
  };
  const awaitsCustomer = order.estado === 'Pendiente' || order.estado === 'Programada';
  const canMarkNoShow = awaitsCustomer && order.fechaProgramada !== null && Date.now() > new Date(order.fechaProgramada).getTime() + NO_SHOW_AFTER_MS;

  return (
    <div className="mt-6 border-t border-line pt-5">
      <p className="mb-4 text-lg">{orderStatuses[order.estado].staff}</p>
      {error && <div className="mb-4"><Alert>{error}</Alert></div>}
      <div className="flex flex-wrap items-end gap-2">
        {order.estado === 'DiagnosticoCompletado' && (
          <Button busy={busy} busyText="Generando" onClick={() => act(`ordenes/${order.id}/factura`, 'Factura enviada al cliente')}>Generar factura</Button>
        )}
        {order.estado === 'EsperandoAprobacionCliente' && (
          <>
            <Button busy={busy} busyText="Aprobando" onClick={() => act(`facturas/${order.facturaId}/aprobar`, 'Factura aprobada')}>El cliente aprobó</Button>
            <Button variant="secondary" onClick={() => setDialog('reject')}>El cliente la rechazó</Button>
          </>
        )}
        {order.estado === 'EsperandoPago' && (
          <PaymentForm busy={busy} onPay={(paymentMethodId) => act(`facturas/${order.facturaId}/pagar`, 'Pago registrado', { paymentMethodId })} />
        )}
        {order.estado === 'Completada' && (
          <Button busy={busy} busyText="Entregando" onClick={() => act(`ordenes/${order.id}/entregar`, 'Vehículo entregado')}>Entregar vehículo</Button>
        )}
        {canMarkNoShow && <Button variant="secondary" onClick={() => setDialog('no-show')}>El cliente no llegó</Button>}
        {canCancel(order.estado) && <Button variant="danger" onClick={() => setDialog('cancel')}>Cancelar orden</Button>}
      </div>
      {dialog === 'cancel' && (
        <ConfirmDialog title="Cancelar la orden" submitText="Cancelar orden" done="Orden cancelada" onClose={close}
          text={`Se cancela la orden ${order.numeroOrden} y se avisa al cliente. No se puede deshacer.`}
          onConfirm={() => send('POST', `ordenes/${order.id}/cancelar`)} />
      )}
      {dialog === 'no-show' && (
        <ConfirmDialog title="El cliente no llegó" submitText="Marcar que no llegó" done="Cita cerrada" onClose={close}
          text="La orden se cierra y el cliente recibe un aviso para que pida otra cita."
          onConfirm={() => send('POST', `ordenes/${order.id}/no-asistio`)} />
      )}
      {dialog === 'reject' && (
        <ReasonDialog title="El cliente rechazó la factura" submitText="Rechazar factura" done="La orden volvió a revisión" onClose={close}
          hint="El jefe de taller lo lee para preparar otra propuesta."
          onReason={(reason) => send('POST', `facturas/${order.facturaId}/rechazar`, { reason })} />
      )}
    </div>
  );
}

function PaymentForm({ busy, onPay }: { busy: boolean; onPay: (paymentMethodId: number) => void }) {
  const methods = useApi<Option[]>('catalogos/metodos-pago');
  return (
    <form className="flex flex-wrap items-end gap-2" onSubmit={(event: FormEvent<HTMLFormElement>) => onPay(readForm(event).number('paymentMethodId'))}>
      <SelectField label="Método de pago" name="paymentMethodId">
        <option value="">Elige cómo pagó</option>
        {methods.data?.map(({ id, nombre }) => <option key={id} value={id}>{nombre}</option>)}
      </SelectField>
      <Button type="submit" busy={busy} busyText="Registrando">Registrar pago</Button>
    </form>
  );
}
