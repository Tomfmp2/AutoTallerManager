import { useState } from 'react';
import { Button } from '../components/Button';
import { FormDialog } from '../components/Dialog';
import { Empty, Load } from '../components/Feedback';
import { TextField } from '../components/Field';
import { Page, Panel } from '../components/Page';
import { SpecialtyChecks } from '../components/SpecialtyChecks';
import { Table } from '../components/Table';
import { send } from '../lib/api';
import { readForm } from '../lib/form';
import type { Mechanic } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';

export function Mechanics() {
  const mechanics = useApi<Mechanic[]>('recepcion/mecanicos');
  const [adding, setAdding] = useState(false);
  const { run, busy, error } = useAction();
  return (
    <Page title="Mecánicos" actions={<Button onClick={() => setAdding(true)}>Registrar mecánico</Button>}>
      <Load resource={mechanics}>
        {(list) => list.length === 0 ? <Panel><Empty title="Todavía no hay mecánicos" /></Panel> : (
          <Table caption="Mecánicos" rows={list} columns={[
            { name: 'Mecánico', cell: (row) => <span className="font-medium">{row.nombre}</span> },
            { title: 'Especialidades', cell: (row) => row.especialidades.join(', ') || <span className="text-steel">Sin especialidad</span> },
            { title: 'Teléfono', cell: (row) => row.telefono ?? <span className="text-steel">Sin teléfono</span> },
            { title: 'Correo', cell: (row) => row.correo },
            { title: 'Órdenes abiertas', align: 'right', cell: (row) => row.ordenesActivas },
          ]} />
        )}
      </Load>
      {adding && (
        <FormDialog title="Registrar un mecánico" submitText="Registrar mecánico" busy={busy} error={error} onClose={() => setAdding(false)}
          onSubmit={async (event) => {
            const form = readForm(event);
            const mechanic = {
              roleName: 'Mecanico',
              firstName: form.text('firstName'),
              lastName: form.text('lastName'),
              email: form.text('email'),
              phone: form.optional('phone'),
              password: form.password('password'),
              specialtyIds: form.numbers('specialtyIds'),
            };
            if (await run(() => send('POST', 'auth/register', mechanic), 'Mecánico registrado')) {
              mechanics.reload();
              setAdding(false);
            }
          }}>
          <NewAccountFields />
          <SpecialtyChecks />
        </FormDialog>
      )}
    </Page>
  );
}

export function NewAccountFields() {
  return (
    <div className="grid gap-4 sm:grid-cols-2">
      <TextField label="Nombre" name="firstName" autoComplete="off" />
      <TextField label="Apellido" name="lastName" autoComplete="off" />
      <TextField label="Correo" name="email" type="email" autoComplete="off" />
      <TextField label="Teléfono" name="phone" type="tel" required={false} autoComplete="off" />
      <TextField label="Contraseña provisional" name="password" type="password" minLength={8} autoComplete="new-password" className="sm:col-span-2"
        hint="Mínimo 8 caracteres. La persona puede cambiarla en Mi cuenta." />
    </div>
  );
}
