import { useSession } from '../lib/session';
import type { Option } from '../lib/types';
import { useApi } from '../lib/useApi';
import { Load } from './Feedback';

const WORKSHOP_CHIEF = 'Jefe de taller';

/** Especialidades de un mecánico. La de jefe da permisos, así que solo la ve el administrador. */
export function SpecialtyChecks({ selected = [] }: { selected?: number[] }) {
  const { rol } = useSession();
  const specialties = useApi<Option[]>('catalogos/especialidades');
  return (
    <fieldset>
      <legend className="mb-2 font-medium">Especialidades</legend>
      <Load resource={specialties}>
        {(options) => (
          <div className="grid gap-x-6 gap-y-1 sm:grid-cols-2">
            {options.filter(({ nombre }) => rol === 'Admin' || nombre !== WORKSHOP_CHIEF).map(({ id, nombre }) => (
              <label key={id} className="flex items-start gap-2 py-1">
                <input type="checkbox" name="specialtyIds" value={id} defaultChecked={selected.includes(id)} className="mt-1 size-4 shrink-0 accent-action" />
                {nombre}
              </label>
            ))}
          </div>
        )}
      </Load>
    </fieldset>
  );
}
