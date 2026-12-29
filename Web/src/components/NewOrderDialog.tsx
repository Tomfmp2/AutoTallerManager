import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { exchange, withQuery } from '../lib/api';
import { readForm } from '../lib/form';
import type { Page, Vehicle } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';
import { useDebounced } from '../lib/useDebounced';
import { AppointmentFields, readAppointment } from './AppointmentFields';
import { FormDialog } from './Dialog';
import { Load } from './Feedback';
import { TextField } from './Field';
import { Plate } from './Plate';

/** Recepción agenda a nombre de un cliente: busca el vehículo y elige servicio y hora. */
export function NewOrderDialog({ onClose }: { onClose: () => void }) {
  const navigate = useNavigate();
  const { run, busy, error, setError } = useAction();
  const [vehicle, setVehicle] = useState<Vehicle>();
  return (
    <FormDialog title="Agendar una cita" submitText="Agendar cita" busy={busy} error={error} onClose={onClose}
      onSubmit={(event) => {
        const form = readForm(event);
        if (!vehicle) {
          setError('Busca y elige el vehículo.');
          return;
        }
        const order = { ...readAppointment(form), vehicleId: vehicle.id, observaciones: form.optional('notes') };
        void run(async () => {
          const { id } = await exchange<{ id: number }>('ordenes', order);
          navigate(`/ordenes/${id}`);
        }, 'Cita agendada');
      }}>
      {vehicle ? (
        <div className="flex flex-wrap items-center gap-4 rounded-control border border-line p-3">
          <Plate text={vehicle.placa} />
          <p className="flex-1">{vehicle.marca} {vehicle.modelo}<span className="block text-sm text-steel">{vehicle.propietarioActual ?? 'Sin dueño registrado'}</span></p>
          <button type="button" className="font-medium text-action hover:underline" onClick={() => setVehicle(undefined)}>Cambiar</button>
        </div>
      ) : (
        <VehicleSearch onPick={setVehicle} />
      )}
      <AppointmentFields />
    </FormDialog>
  );
}

function VehicleSearch({ onPick }: { onPick: (vehicle: Vehicle) => void }) {
  const [search, setSearch] = useState('');
  const term = useDebounced(search.trim());
  const results = useApi<Page<Vehicle>>(term ? withQuery('vehiculos', { search: term, pageSize: 5 }) : null, { keepPrevious: true });
  return (
    <div>
      <TextField label="Vehículo" type="search" required={false} value={search} placeholder="Placa, marca o dueño"
        hint="Si no aparece, regístralo primero en Vehículos." onChange={(event) => setSearch(event.target.value)}
        onKeyDown={(event) => {
          if (event.key === 'Enter') event.preventDefault();
        }} />
      {term && search && (
        <div className="mt-2 rounded-control border border-line">
          <Load resource={results}>
            {({ items }) => items.length === 0 ? <p className="px-3 py-3 text-steel">Ningún vehículo coincide.</p> : (
              <ul className="divide-y divide-line">
                {items.map((vehicle) => (
                  <li key={vehicle.id}>
                    <button type="button" onClick={() => onPick(vehicle)} className="flex w-full items-center gap-4 px-3 py-2 text-left hover:bg-floor">
                      <Plate text={vehicle.placa} />
                      <span>{vehicle.marca} {vehicle.modelo}<span className="block text-sm text-steel">{vehicle.propietarioActual ?? 'Sin dueño registrado'}</span></span>
                    </button>
                  </li>
                ))}
              </ul>
            )}
          </Load>
        </div>
      )}
    </div>
  );
}
