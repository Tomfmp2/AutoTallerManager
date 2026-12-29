import { date, money } from '../lib/format';
import type { Invoice } from '../lib/types';
import { InvoiceBadge } from './Status';

export function InvoiceView({ invoice }: { invoice: Invoice }) {
  return (
    <div className="@container">
      <div className="mb-4 flex flex-wrap items-center justify-between gap-2">
        <p><span className="font-semibold">{invoice.numeroFactura}</span> <span className="text-steel">del {date(invoice.fechaFactura)}</span></p>
        <InvoiceBadge status={invoice.estadoPago} />
      </div>
      <table className="w-full tabular-nums">
        <caption className="sr-only">Detalle de la factura {invoice.numeroFactura}</caption>
        <thead className="text-left text-sm text-steel">
          <tr>
            <th scope="col" className="pb-2 font-medium">Concepto</th>
            <th scope="col" className="hidden pb-2 pl-4 text-right font-medium @md:table-cell">Cantidad</th>
            <th scope="col" className="hidden pb-2 pl-4 text-right font-medium @md:table-cell">Precio</th>
            <th scope="col" className="pb-2 pl-4 text-right font-medium">Subtotal</th>
          </tr>
        </thead>
        <tbody className="border-y border-line">
          {invoice.detalles.map((line) => (
            <tr key={line.concepto} className="align-top">
              <td className="py-2 pr-3">
                {line.concepto}
                <span className="block text-sm text-steel @md:hidden">{line.cantidad} × {money(line.precioUnitario)}</span>
              </td>
              <td className="hidden py-2 pl-4 text-right @md:table-cell">{line.cantidad}</td>
              <td className="hidden py-2 pl-4 text-right @md:table-cell">{money(line.precioUnitario)}</td>
              <td className="py-2 pl-4 text-right">{money(line.subtotal)}</td>
            </tr>
          ))}
        </tbody>
      </table>
      <dl className="mt-3 ml-auto max-w-64 space-y-1 tabular-nums">
        <Row label="Subtotal" value={money(invoice.subtotal)} />
        <Row label="IVA" value={money(invoice.iva)} />
        <Row label="Total" value={money(invoice.total)} strong />
      </dl>
      {invoice.metodoPago && <p className="mt-3 text-right text-steel">Pagada con {invoice.metodoPago}</p>}
    </div>
  );
}

function Row({ label, value, strong = false }: { label: string; value: string; strong?: boolean }) {
  return (
    <div className={`flex justify-between gap-6 ${strong ? 'border-t border-line pt-2 text-lg font-semibold' : ''}`}>
      <dt>{label}</dt>
      <dd>{value}</dd>
    </div>
  );
}
