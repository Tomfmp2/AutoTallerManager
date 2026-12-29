import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Button } from '../components/Button';
import { Dialog } from '../components/Dialog';
import { Empty, Load } from '../components/Feedback';
import { SearchField } from '../components/Field';
import { InvoiceView } from '../components/InvoiceView';
import { Page, Panel } from '../components/Page';
import { InvoiceBadge } from '../components/Status';
import { Pager, Table } from '../components/Table';
import { Tabs } from '../components/Tabs';
import { withQuery } from '../lib/api';
import { date, money } from '../lib/format';
import { invoiceStatuses } from '../lib/orders';
import { frontDesk, useSession } from '../lib/session';
import type { Invoice, InvoiceSearch, InvoiceStatus } from '../lib/types';
import { useApi } from '../lib/useApi';
import { useDebounced } from '../lib/useDebounced';

type Filter = InvoiceStatus | 'todas';

const filters: { id: Filter; label: string }[] = [
  { id: 'todas', label: 'Todas' },
  { id: 'PendienteAprobacion', label: invoiceStatuses.PendienteAprobacion.label },
  { id: 'AprobadaPorCliente', label: invoiceStatuses.AprobadaPorCliente.label },
  { id: 'Pagada', label: 'Pagadas' },
  { id: 'Rechazada', label: 'Rechazadas' },
  { id: 'Anulada', label: 'Anuladas' },
];

export function Invoices() {
  const { rol } = useSession();
  const [filter, setFilter] = useState<Filter>('todas');
  const [search, setSearch] = useState('');
  const [pageNumber, setPageNumber] = useState(1);
  const [open, setOpen] = useState<Invoice>();
  const invoices = useApi<InvoiceSearch>(
    withQuery('facturas', { estado: filter === 'todas' ? null : filter, search: useDebounced(search.trim()), pageNumber, pageSize: 12 }),
    { keepPrevious: true },
  );

  return (
    <Page title="Facturas">
      <div className="mb-4 space-y-3">
        <Tabs label="Estado de la factura" options={filters} value={filter} onChange={(id) => {
          setPageNumber(1);
          setFilter(id);
        }} />
        <SearchField label="Buscar una factura" placeholder="Número, placa o cliente" value={search} onSearch={(value) => {
          setPageNumber(1);
          setSearch(value);
        }} />
      </div>
      <Load resource={invoices}>
        {({ facturas, cobrado, porCobrar }) => (
          <>
            <dl className="mb-4 flex flex-wrap gap-x-10 gap-y-2">
              <div><dt className="text-steel">Cobrado</dt><dd className="font-plate text-3xl font-semibold tabular-nums">{money(cobrado)}</dd></div>
              <div><dt className="text-steel">Por cobrar</dt><dd className="font-plate text-3xl font-semibold tabular-nums">{money(porCobrar)}</dd></div>
            </dl>
            {facturas.items.length === 0 ? <Panel><Empty title="Ninguna factura coincide" /></Panel> : (
              <>
                <Table caption="Facturas" rows={facturas.items} columns={[
                  { name: 'Factura', cell: (row) => (
                    <span><span className="font-medium">{row.numeroFactura}</span><span className="block text-sm text-steel">{date(row.fechaFactura)}</span></span>
                  ) },
                  { title: 'Cliente', cell: (row) => row.clienteNombre },
                  { title: 'Vehículo', cell: (row) => [row.vehiclePlaca, row.vehiculoNombre].filter(Boolean).join(', ') },
                  { title: 'Pago', cell: (row) => row.metodoPago ?? <span className="text-steel">Sin pagar</span> },
                  { title: 'Total', align: 'right', cell: (row) => money(row.total) },
                  { title: 'Estado', cell: (row) => <InvoiceBadge status={row.estadoPago} /> },
                  { name: 'Acciones', align: 'right', cell: (row) => <Button variant="quiet" aria-label={`Ver la factura ${row.numeroFactura}`} onClick={() => setOpen(row)}>Ver</Button> },
                ]} />
                <Pager page={facturas} onPage={setPageNumber} />
              </>
            )}
          </>
        )}
      </Load>
      {open && (
        <Dialog title={`Factura de ${open.clienteNombre ?? 'cliente sin nombre'}`} onClose={() => setOpen(undefined)}>
          <InvoiceView invoice={open} />
          {frontDesk.includes(rol) && (
            <p className="mt-5 border-t border-line pt-4">
              <Link to={`/ordenes/${open.ordenServicioId}`} className="font-medium text-action underline-offset-4 hover:underline">Ir a la orden {open.numeroOrden}</Link>
            </p>
          )}
        </Dialog>
      )}
    </Page>
  );
}
