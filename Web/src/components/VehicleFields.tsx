import { useState } from 'react';
import type { readForm } from '../lib/form';
import type { VehicleCatalogs } from '../lib/types';
import { useApi } from '../lib/useApi';
import { Load } from './Feedback';
import { SelectField, TextArea, TextField } from './Field';

const OLDEST_YEAR = 1950;

/** Datos de un vehículo nuevo. Los usan el cliente y recepción. */
export function VehicleFields() {
  const catalogs = useApi<VehicleCatalogs>('catalogos/vehiculos');
  const [brandId, setBrandId] = useState('');
  return (
    <Load resource={catalogs}>
      {({ brands, models, colors }) => (
        <div className="grid gap-4 sm:grid-cols-2">
          <SelectField label="Marca" value={brandId} onChange={(event) => setBrandId(event.target.value)}>
            <option value="">Elige la marca</option>
            {brands.map(({ id, name }) => <option key={id} value={id}>{name}</option>)}
          </SelectField>
          <SelectField label="Modelo" name="modelId" key={brandId} disabled={!brandId}>
            <option value="">{brandId ? 'Elige el modelo' : 'Elige antes la marca'}</option>
            {models.filter((model) => String(model.brandId) === brandId).map(({ id, name }) => <option key={id} value={id}>{name}</option>)}
          </SelectField>
          <SelectField label="Color" name="colorId">
            <option value="">Elige el color</option>
            {colors.map(({ id, name }) => <option key={id} value={id}>{name}</option>)}
          </SelectField>
          <TextField label="Año" name="anio" type="number" min={OLDEST_YEAR} max={new Date().getFullYear() + 1} />
          <TextField label="Placa" name="placa" placeholder="ABC123" maxLength={10} autoCapitalize="characters" autoComplete="off" />
          <TextField label="Kilometraje" name="kilometraje" type="number" min={0} />
          <TextField label="VIN" name="vin" required={false} minLength={17} maxLength={17} className="sm:col-span-2" hint="Son 17 caracteres. Está en la tarjeta de propiedad." />
          <TextArea label="Notas" name="notas" required={false} rows={2} maxLength={500} className="sm:col-span-2" placeholder="Rayones, accesorios, ruidos" />
        </div>
      )}
    </Load>
  );
}

export const readVehicle = (form: ReturnType<typeof readForm>) => ({
  modelId: form.number('modelId'),
  colorId: form.number('colorId'),
  anio: form.number('anio'),
  placa: form.text('placa'),
  kilometraje: form.number('kilometraje'),
  vin: form.optional('vin'),
  notas: form.optional('notas'),
});
