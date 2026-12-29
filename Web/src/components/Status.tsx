import { invoiceStatuses, orderStatuses, orderStops, type OrderStatus, type Tone } from '../lib/orders';
import type { InvoiceStatus } from '../lib/types';

const tones: Record<Tone, string> = {
  idle: 'bg-idle-soft text-idle',
  info: 'bg-info-soft text-info',
  wait: 'bg-wait-soft text-wait',
  go: 'bg-go-soft text-go',
  stop: 'bg-stop-soft text-stop',
};

export function Badge({ tone, children }: { tone: Tone; children: string }) {
  return <span className={`inline-block rounded px-2 py-0.5 text-sm font-medium whitespace-nowrap ${tones[tone]}`}>{children}</span>;
}

export function OrderBadge({ status }: { status: OrderStatus }) {
  const { label, tone } = orderStatuses[status];
  return <Badge tone={tone}>{label}</Badge>;
}

export function InvoiceBadge({ status }: { status: InvoiceStatus }) {
  const { label, tone } = invoiceStatuses[status];
  return <Badge tone={tone}>{label}</Badge>;
}

/** El recorrido de la orden, de la cita a la entrega. */
export function Route({ status }: { status: OrderStatus }) {
  const { stop } = orderStatuses[status];
  if (stop === null) return null;
  const share = ((stop + 0.5) / orderStops.length) * 100;
  return (
    <div>
      <div className="road" aria-hidden>
        <div className="road-done" style={{ width: stop === orderStops.length - 1 ? '100%' : `${share}%` }} />
      </div>
      <ol className="mt-2 hidden grid-cols-7 text-center text-sm sm:grid">
        {orderStops.map((name, index) => (
          <li key={name} aria-current={index === stop ? 'step' : undefined}
            className={index === stop ? 'font-semibold' : index < stop ? '' : 'text-steel'}>
            {name}
          </li>
        ))}
      </ol>
      <p className="mt-2 text-sm sm:hidden">
        <span className="font-semibold">{orderStops[stop]}</span>
        <span className="text-steel">, parada {stop + 1} de {orderStops.length}</span>
      </p>
    </div>
  );
}
