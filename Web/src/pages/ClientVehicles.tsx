import { useState } from 'react';
import { Button } from '../components/Button';
import { FormDialog } from '../components/Dialog';
import { Empty, Load } from '../components/Feedback';
import { Page, Panel } from '../components/Page';
import { Plate } from '../components/Plate';
import { OrderBadge } from '../components/Status';
import { readVehicle, VehicleFields } from '../components/VehicleFields';
import { send } from '../lib/api';
import { readForm } from '../lib/form';
import { number } from '../lib/format';
import type { OwnVehicle } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';

export function ClientVehicles() {
  const vehicles = useApi<OwnVehicle[]>('cliente/vehiculos');
  const [adding, setAdding] = useState(false);
  const { run, busy, error } = useAction();

  return (
    <Page title="Mis vehículos" actions={<Button onClick={() => setAdding(true)}>Registrar vehículo</Button>}>
      <Load resource={vehicles}>
        {(list) => list.length === 0 ? (
          <Panel><Empty title="Todavía no has registrado ningún vehículo"><p>Con el primero ya puedes pedir una cita.</p></Empty></Panel>
        ) : (
          <ul className="grid gap-4 md:grid-cols-2">
            {list.map((vehicle) => (
              <li key={vehicle.id} className="flex flex-wrap items-center gap-5 rounded-panel border border-line bg-paper p-5">
                <Plate text={vehicle.placa} size="lg" />
                <div>
                  <p className="text-lg font-semibold">{vehicle.marca} {vehicle.modelo} {vehicle.anio}</p>
                  <p className="text-steel">{vehicle.color}, {number(vehicle.kilometraje)} km</p>
                  {vehicle.estadoOrdenActiva && <p className="mt-1"><OrderBadge status={vehicle.estadoOrdenActiva} /></p>}
                </div>
              </li>
            ))}
          </ul>
        )}
      </Load>
      {adding && (
        <FormDialog title="Registrar un vehículo" submitText="Registrar vehículo" busy={busy} error={error} onClose={() => setAdding(false)}
          onSubmit={async (event) => {
            const vehicle = readVehicle(readForm(event));
            if (await run(() => send('POST', 'cliente/vehiculos', vehicle), 'Vehículo registrado')) {
              vehicles.reload();
              setAdding(false);
            }
          }}>
          <VehicleFields />
        </FormDialog>
      )}
    </Page>
  );
}
