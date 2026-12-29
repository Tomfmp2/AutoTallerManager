import { useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { Button } from '../components/Button';
import { Empty, Load } from '../components/Feedback';
import { SearchField } from '../components/Field';
import { NewOrderDialog } from '../components/NewOrderDialog';
import { Page, Panel } from '../components/Page';
import { Plate } from '../components/Plate';
import { OrderBadge } from '../components/Status';
import { Pager, Table } from '../components/Table';
import { Tabs } from '../components/Tabs';
import { withQuery } from '../lib/api';
import { dateTime, money } from '../lib/format';
import { stages } from '../lib/orders';
import type { Order, Page as PageOf } from '../lib/types';
import { useApi } from '../lib/useApi';
import { useDebounced } from '../lib/useDebounced';

const PAGE_SIZE = 12;
const POLL_MS = 30_000;

export function Orders() {
  const [params, setParams] = useSearchParams();
  const stageId = params.get('etapa') ?? 'todas';
  const stage = stages.find(({ id }) => id === stageId);
  const [search, setSearch] = useState('');
  const [pageNumber, setPageNumber] = useState(1);
  const [scheduling, setScheduling] = useState(false);
  const orders = useApi<PageOf<Order>>(
    withQuery('ordenes', { estados: stage?.statuses, search: useDebounced(search.trim()), pageNumber, pageSize: PAGE_SIZE }),
    { keepPrevious: true, pollMs: POLL_MS },
  );

  return (
    <Page title="Órdenes" actions={<Button onClick={() => setScheduling(true)}>Agendar cita</Button>}>
      <div className="mb-4 space-y-3">
        <Tabs label="Etapa de la orden" options={stages} value={stage?.id ?? 'todas'} onChange={(id) => {
          setPageNumber(1);
          setParams(id === 'todas' ? {} : { etapa: id });
        }} />
        <SearchField label="Buscar una orden" placeholder="Placa, cliente o número" value={search} onSearch={(value) => {
          setPageNumber(1);
          setSearch(value);
        }} />
      </div>
      <Load resource={orders}>
        {(page) => page.items.length === 0 ? (
          <Panel><Empty title="No hay órdenes en esta etapa">{search && <p>Prueba con otra placa o quita la búsqueda.</p>}</Empty></Panel>
        ) : (
          <>
            <Table caption="Órdenes de servicio" rows={page.items} columns={[
              { name: 'Orden', cell: (order) => (
                <Link to={`/ordenes/${order.id}`} className="flex items-center gap-4 rounded-control">
                  <Plate text={order.vehiclePlaca} />
                  <span className="text-left">
                    <span className="block font-medium text-action underline-offset-4 hover:underline">{order.tipoServicio}</span>
                    <span className="block text-sm text-steel">{order.numeroOrden}, {order.vehiculoNombre}</span>
                  </span>
                </Link>
              ) },
              { title: 'Cliente', cell: (order) => order.clienteNombre },
              { title: 'Mecánico', cell: (order) => order.mecanicoNombre ?? <span className="text-steel">Sin asignar</span> },
              { title: 'Cita', cell: (order) => order.fechaProgramada && dateTime(order.fechaProgramada) },
              { title: 'Total', align: 'right', cell: (order) => order.totalFactura === null ? <span className="text-steel">Sin factura</span> : money(order.totalFactura) },
              { title: 'Estado', cell: (order) => <OrderBadge status={order.estado} /> },
            ]} />
            <Pager page={page} onPage={setPageNumber} />
          </>
        )}
      </Load>
      {scheduling && <NewOrderDialog onClose={() => setScheduling(false)} />}
    </Page>
  );
}
