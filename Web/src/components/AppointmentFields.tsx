import { useState } from 'react';
import type { readForm } from '../lib/form';
import { hours, money, today } from '../lib/format';
import type { ServiceType } from '../lib/types';
import { useApi } from '../lib/useApi';
import { Load } from './Feedback';
import { SelectField, TextArea, TextField } from './Field';

const OPENING_HOUR = 7;
const LAST_HOUR = 16;

// Cada media hora desde que abre el taller. El servidor revisa que el servicio quepa en el horario.
const slots = Array.from({ length: (LAST_HOUR - OPENING_HOUR + 1) * 2 }, (_, index) => {
  const hour = String(OPENING_HOUR + Math.floor(index / 2)).padStart(2, '0');
  return `${hour}:${index % 2 === 0 ? '00' : '30'}`;
});

export function AppointmentFields() {
  const services = useApi<ServiceType[]>('catalogos/servicios');
  const [serviceId, setServiceId] = useState('');
  return (
    <Load resource={services}>
      {(list) => {
        const service = list.find(({ id }) => String(id) === serviceId);
        return (
          <div className="grid gap-4 sm:grid-cols-2">
            <SelectField label="Servicio" name="serviceTypeId" className="sm:col-span-2" value={serviceId}
              onChange={(event) => setServiceId(event.target.value)}
              hint={service && `Toma unas ${hours(service.estimatedDurationHours)}. La mano de obra cuesta cerca de ${money(service.estimatedDurationHours * service.pricePerHour)} más IVA; el diagnóstico da el valor final.`}>
              <option value="">Elige el servicio</option>
              {list.map(({ id, name }) => <option key={id} value={id}>{name}</option>)}
            </SelectField>
            <TextField label="Día" name="day" type="date" min={today()} hint="Lunes a viernes de 7 a. m. a 5 p. m.; sábados hasta las 12." />
            <SelectField label="Hora" name="time">
              <option value="">Elige la hora</option>
              {slots.map((slot) => <option key={slot}>{slot}</option>)}
            </SelectField>
            <TextArea label="Qué le pasa al vehículo" name="notes" required={false} maxLength={500} className="sm:col-span-2"
              placeholder="Chilla al frenar, sobre todo en bajada" />
          </div>
        );
      }}
    </Load>
  );
}

export const readAppointment = (form: ReturnType<typeof readForm>) => ({
  serviceTypeId: form.number('serviceTypeId'),
  // Sin zona horaria: el servidor la entiende como hora de Colombia.
  scheduledDate: `${form.text('day')}T${form.text('time')}:00`,
});
