import { useState } from 'react';
import { Button } from '../components/Button';
import { FormDialog } from '../components/Dialog';
import { Empty, Load } from '../components/Feedback';
import { SearchField, TextField } from '../components/Field';
import { Page, Panel } from '../components/Page';
import { ConfirmDialog } from '../components/ReasonDialog';
import { Pager, Table } from '../components/Table';
import { send, withQuery } from '../lib/api';
import { readForm } from '../lib/form';
import { date } from '../lib/format';
import type { Customer, Page as PageOf } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';
import { useDebounced } from '../lib/useDebounced';

type Editing = { mode: 'new' } | { mode: 'edit' | 'delete'; customer: Customer };

export function Customers() {
  const [search, setSearch] = useState('');
  const [pageNumber, setPageNumber] = useState(1);
  const [editing, setEditing] = useState<Editing>();
  const customers = useApi<PageOf<Customer>>(
    withQuery('clientes', { search: useDebounced(search.trim()), pageNumber, pageSize: 12 }), { keepPrevious: true });
  const close = () => {
    setEditing(undefined);
    customers.reload();
  };

  return (
    <Page title="Clientes" actions={<Button onClick={() => setEditing({ mode: 'new' })}>Registrar cliente</Button>}>
      <div className="mb-4">
        <SearchField label="Buscar un cliente" placeholder="Nombre o correo" value={search} onSearch={(value) => {
          setPageNumber(1);
          setSearch(value);
        }} />
      </div>
      <Load resource={customers}>
        {(page) => page.items.length === 0 ? <Panel><Empty title="Ningún cliente coincide" /></Panel> : (
          <>
            <Table caption="Clientes" rows={page.items} columns={[
              { name: 'Cliente', cell: (row) => <span className="font-medium">{row.nombre}</span> },
              { title: 'Correo', cell: (row) => row.correo ?? <span className="text-steel">Sin correo</span> },
              { title: 'Teléfono', cell: (row) => row.telefono ?? <span className="text-steel">Sin teléfono</span> },
              { title: 'Vehículos', align: 'right', cell: (row) => row.totalVehiculos },
              { title: 'Desde', cell: (row) => date(row.createdAt) },
              { name: 'Acciones', align: 'right', cell: (row) => (
                <span className="flex justify-end">
                  <Button variant="quiet" aria-label={`Editar a ${row.nombre}`} onClick={() => setEditing({ mode: 'edit', customer: row })}>Editar</Button>
                  <Button variant="quiet" aria-label={`Eliminar a ${row.nombre}`} onClick={() => setEditing({ mode: 'delete', customer: row })}>Eliminar</Button>
                </span>
              ) },
            ]} />
            <Pager page={page} onPage={setPageNumber} />
          </>
        )}
      </Load>
      {editing && editing.mode !== 'delete' && <CustomerDialog customer={editing.mode === 'edit' ? editing.customer : undefined} onClose={close} />}
      {editing?.mode === 'delete' && (
        <ConfirmDialog title={`Eliminar a ${editing.customer.nombre}`} submitText="Eliminar cliente" done="Cliente eliminado" onClose={close}
          text="Deja de aparecer en las listas. Sus órdenes y facturas se conservan."
          onConfirm={() => send('DELETE', `clientes/${editing.customer.id}`)} />
      )}
    </Page>
  );
}

function CustomerDialog({ customer, onClose }: { customer?: Customer; onClose: () => void }) {
  const { run, busy, error } = useAction();
  return (
    <FormDialog title={customer ? 'Editar cliente' : 'Registrar un cliente'} submitText={customer ? 'Guardar cambios' : 'Registrar cliente'}
      busy={busy} error={error} onClose={onClose}
      onSubmit={async (event) => {
        const form = readForm(event);
        const contact = { nombre: form.text('nombre'), telefono: form.text('telefono'), direccion: form.optional('direccion') };
        const saved = customer
          ? await run(() => send('PUT', `clientes/${customer.id}`, contact), 'Cambios guardados')
          : await run(() => send('POST', 'clientes', { ...contact, correo: form.text('correo') }), 'Cliente registrado');
        if (saved) onClose();
      }}>
      <TextField label="Nombre completo" name="nombre" defaultValue={customer?.nombre} maxLength={150} />
      <TextField label="Teléfono" name="telefono" type="tel" defaultValue={customer?.telefono ?? ''} maxLength={20} />
      {!customer && <TextField label="Correo" name="correo" type="email" />}
      <TextField label="Dirección" name="direccion" required={false} defaultValue={customer?.direccion ?? ''} maxLength={200} />
    </FormDialog>
  );
}
