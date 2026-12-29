import { useState } from 'react';
import { Button } from '../components/Button';
import { FormDialog } from '../components/Dialog';
import { Empty, Load } from '../components/Feedback';
import { SearchField, SelectField, TextArea, TextField } from '../components/Field';
import { Page, Panel } from '../components/Page';
import { Plate } from '../components/Plate';
import { ConfirmDialog } from '../components/ReasonDialog';
import { Pager, Table } from '../components/Table';
import { readVehicle, VehicleFields } from '../components/VehicleFields';
import { send, withQuery } from '../lib/api';
import { readForm } from '../lib/form';
import { number } from '../lib/format';
import type { Customer, Page as PageOf, Vehicle } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';
import { useDebounced } from '../lib/useDebounced';

type Editing = { mode: 'new' } | { mode: 'edit' | 'delete'; vehicle: Vehicle };

export function Vehicles() {
  const [search, setSearch] = useState('');
  const [pageNumber, setPageNumber] = useState(1);
  const [editing, setEditing] = useState<Editing>();
  const vehicles = useApi<PageOf<Vehicle>>(
    withQuery('vehiculos', { search: useDebounced(search.trim()), pageNumber, pageSize: 12 }), { keepPrevious: true });
  const close = () => {
    setEditing(undefined);
    vehicles.reload();
  };

  return (
    <Page title="Vehículos" actions={<Button onClick={() => setEditing({ mode: 'new' })}>Registrar vehículo</Button>}>
      <div className="mb-4">
        <SearchField label="Buscar un vehículo" placeholder="Placa, marca o dueño" value={search} onSearch={(value) => {
          setPageNumber(1);
          setSearch(value);
        }} />
      </div>
      <Load resource={vehicles}>
        {(page) => page.items.length === 0 ? <Panel><Empty title="Ningún vehículo coincide" /></Panel> : (
          <>
            <Table caption="Vehículos" rows={page.items} columns={[
              { name: 'Placa', cell: (row) => <Plate text={row.placa} /> },
              { title: 'Vehículo', cell: (row) => (
                <span><span className="font-medium">{row.marca} {row.modelo}</span><span className="block text-sm text-steel">{row.color}, {row.anio}</span></span>
              ) },
              { title: 'Dueño', cell: (row) => row.propietarioActual ?? <span className="text-steel">Sin dueño</span> },
              { title: 'Kilometraje', align: 'right', cell: (row) => `${number(row.kilometraje)} km` },
              { title: 'Órdenes', align: 'right', cell: (row) => row.totalOrdenesServicio },
              { name: 'Acciones', align: 'right', cell: (row) => (
                <span className="flex justify-end">
                  <Button variant="quiet" aria-label={`Editar el vehículo ${row.placa ?? row.modelo}`} onClick={() => setEditing({ mode: 'edit', vehicle: row })}>Editar</Button>
                  <Button variant="quiet" aria-label={`Eliminar el vehículo ${row.placa ?? row.modelo}`} onClick={() => setEditing({ mode: 'delete', vehicle: row })}>Eliminar</Button>
                </span>
              ) },
            ]} />
            <Pager page={page} onPage={setPageNumber} />
          </>
        )}
      </Load>
      {editing?.mode === 'new' && <NewVehicleDialog onClose={close} />}
      {editing?.mode === 'edit' && <EditVehicleDialog vehicle={editing.vehicle} onClose={close} />}
      {editing?.mode === 'delete' && (
        <ConfirmDialog title={`Eliminar el vehículo ${editing.vehicle.placa ?? ''}`} submitText="Eliminar vehículo" done="Vehículo eliminado" onClose={close}
          text="Deja de aparecer en las listas. Sus órdenes y facturas se conservan."
          onConfirm={() => send('DELETE', `vehiculos/${editing.vehicle.id}`)} />
      )}
    </Page>
  );
}

function NewVehicleDialog({ onClose }: { onClose: () => void }) {
  const { run, busy, error } = useAction();
  const [search, setSearch] = useState('');
  const customers = useApi<PageOf<Customer>>(withQuery('clientes', { search: useDebounced(search.trim()), pageSize: 20 }), { keepPrevious: true });
  return (
    <FormDialog title="Registrar un vehículo" submitText="Registrar vehículo" busy={busy} error={error} onClose={onClose}
      onSubmit={async (event) => {
        const form = readForm(event);
        const vehicle = { ...readVehicle(form), customerId: form.number('customerId') };
        if (await run(() => send('POST', 'vehiculos', vehicle), 'Vehículo registrado')) onClose();
      }}>
      <div className="grid gap-4 sm:grid-cols-2">
        <TextField label="Buscar al dueño" type="search" required={false} value={search} onChange={(event) => setSearch(event.target.value)} />
        <SelectField label="Dueño" name="customerId">
          <option value="">Elige el dueño</option>
          {customers.data?.items.map(({ id, nombre }) => <option key={id} value={id}>{nombre}</option>)}
        </SelectField>
      </div>
      <VehicleFields />
    </FormDialog>
  );
}

function EditVehicleDialog({ vehicle, onClose }: { vehicle: Vehicle; onClose: () => void }) {
  const { run, busy, error } = useAction();
  return (
    <FormDialog title={`Editar ${vehicle.marca} ${vehicle.modelo}`} submitText="Guardar cambios" busy={busy} error={error} onClose={onClose}
      onSubmit={async (event) => {
        const form = readForm(event);
        const changes = { placa: form.optional('placa'), kilometraje: form.number('kilometraje'), notas: form.optional('notas') };
        if (await run(() => send('PUT', `vehiculos/${vehicle.id}`, changes), 'Cambios guardados')) onClose();
      }}>
      <TextField label="Placa" name="placa" defaultValue={vehicle.placa ?? ''} maxLength={10} />
      <TextField label="Kilometraje" name="kilometraje" type="number" min={0} defaultValue={vehicle.kilometraje} />
      <TextArea label="Notas" name="notas" required={false} defaultValue={vehicle.notas ?? ''} maxLength={500} />
    </FormDialog>
  );
}
