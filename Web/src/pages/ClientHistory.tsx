import { Empty, Load } from '../components/Feedback';
import { InvoiceView } from '../components/InvoiceView';
import { OrderHeading } from '../components/OrderCard';
import { Page, Panel } from '../components/Page';
import { ReportsOf } from '../components/ReportsOf';
import { date } from '../lib/format';
import { isClosed, orderStatuses } from '../lib/orders';
import type { Invoice, Order } from '../lib/types';
import { useApi } from '../lib/useApi';

export function ClientHistory() {
  const orders = useApi<Order[]>('cliente/ordenes');
  const invoices = useApi<Invoice[]>('cliente/facturas');
  return (
    <Page title="Historial" intro="Los trabajos que ya terminaron, con su factura y lo que escribió el mecánico.">
      <Load resource={orders}>
        {(list) => {
          const closed = list.filter(({ estado }) => isClosed(estado));
          if (closed.length === 0) return <Panel><Empty title="Todavía no tienes trabajos terminados" /></Panel>;
          return (
            <ul className="space-y-4">
              {closed.map((order) => {
                const invoice = invoices.data?.find(({ id }) => id === order.facturaId);
                return (
                  <li key={order.id}>
                    <Panel>
                      <OrderHeading order={order} />
                      <p className="mt-4">
                        {order.fechaEntrega ? `Recogiste tu carro el ${date(order.fechaEntrega)}.` : orderStatuses[order.estado].owner}
                      </p>
                      <div className="mt-4 space-y-4 border-t border-line pt-4">
                        {invoice && (
                          <details>
                            <summary className="w-fit rounded-control font-medium text-action underline-offset-4 hover:underline">Factura {invoice.numeroFactura}</summary>
                            <div className="mt-4"><InvoiceView invoice={invoice} /></div>
                          </details>
                        )}
                        <ReportsOf path={`cliente/ordenes/${order.id}/informes`} />
                      </div>
                    </Panel>
                  </li>
                );
              })}
            </ul>
          );
        }}
      </Load>
    </Page>
  );
}
