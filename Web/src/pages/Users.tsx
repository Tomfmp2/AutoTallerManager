import { useState } from 'react';
import { Button } from '../components/Button';
import { FormDialog } from '../components/Dialog';
import { Empty, Load } from '../components/Feedback';
import { SearchField, SelectField, TextField } from '../components/Field';
import { Page, Panel } from '../components/Page';
import { SpecialtyChecks } from '../components/SpecialtyChecks';
import { Badge } from '../components/Status';
import { Table } from '../components/Table';
import { send, withQuery } from '../lib/api';
import { readForm } from '../lib/form';
import { dateTime } from '../lib/format';
import { roleLabels, useSession } from '../lib/session';
import type { Account } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';
import { useDebounced } from '../lib/useDebounced';
import { NewAccountFields } from './Mechanics';

const roles = Object.entries(roleLabels);

export function Users() {
  const [search, setSearch] = useState('');
  const [editing, setEditing] = useState<Account | 'new'>();
  const users = useApi<Account[]>(withQuery('admin/usuarios', { searchTerm: useDebounced(search.trim()) }), { keepPrevious: true });
  const close = () => {
    setEditing(undefined);
    users.reload();
  };

  return (
    <Page title="Usuarios" actions={<Button onClick={() => setEditing('new')}>Crear cuenta</Button>}>
      <div className="mb-4"><SearchField label="Buscar una cuenta" placeholder="Nombre o correo" value={search} onSearch={setSearch} /></div>
      <Load resource={users}>
        {(list) => list.length === 0 ? <Panel><Empty title="Ninguna cuenta coincide" /></Panel> : (
          <Table caption="Cuentas" rows={list} columns={[
            { name: 'Persona', cell: (row) => (
              <span><span className="font-medium">{row.firstName} {row.lastName}</span><span className="block text-sm text-steel">{row.email}</span></span>
            ) },
            { title: 'Rol', cell: (row) => roleLabels[row.role] },
            { title: 'Teléfono', cell: (row) => row.phone ?? <span className="text-steel">Sin teléfono</span> },
            { title: 'Última entrada', cell: (row) => row.lastLoginDate ? dateTime(row.lastLoginDate) : <span className="text-steel">Nunca</span> },
            { title: 'Estado', cell: (row) => <Badge tone={row.isActive ? 'go' : 'idle'}>{row.isActive ? 'Activa' : 'Desactivada'}</Badge> },
            { name: 'Acciones', align: 'right', cell: (row) => <Button variant="quiet" aria-label={`Editar la cuenta de ${row.firstName} ${row.lastName}`} onClick={() => setEditing(row)}>Editar</Button> },
          ]} />
        )}
      </Load>
      {editing === 'new' && <NewUserDialog onClose={close} />}
      {editing && editing !== 'new' && <EditUserDialog account={editing} onClose={close} />}
    </Page>
  );
}

function RoleSelect({ role, onChange, disabled }: { role: string; onChange: (role: string) => void; disabled?: boolean }) {
  return (
    <SelectField label="Rol" value={role} disabled={disabled} onChange={(event) => onChange(event.target.value)}
      hint={disabled ? 'No puedes cambiar tu propio rol.' : undefined}>
      <option value="">Elige el rol</option>
      {roles.map(([id, label]) => <option key={id} value={id}>{label}</option>)}
    </SelectField>
  );
}

function NewUserDialog({ onClose }: { onClose: () => void }) {
  const { run, busy, error } = useAction();
  const [role, setRole] = useState('');
  return (
    <FormDialog title="Crear una cuenta" submitText="Crear cuenta" busy={busy} error={error} onClose={onClose}
      onSubmit={async (event) => {
        const form = readForm(event);
        const account = {
          roleName: role,
          firstName: form.text('firstName'),
          lastName: form.text('lastName'),
          email: form.text('email'),
          phone: form.optional('phone'),
          password: form.password('password'),
          specialtyIds: form.numbers('specialtyIds'),
        };
        if (await run(() => send('POST', 'auth/register', account), 'Cuenta creada')) onClose();
      }}>
      <RoleSelect role={role} onChange={setRole} />
      <NewAccountFields />
      {role === 'Mecanico' && <SpecialtyChecks />}
    </FormDialog>
  );
}

function EditUserDialog({ account, onClose }: { account: Account; onClose: () => void }) {
  const { userId } = useSession();
  const { run, busy, error } = useAction();
  const [role, setRole] = useState<string>(account.role);
  const isMine = account.id === userId;
  return (
    <FormDialog title={`Cuenta de ${account.firstName} ${account.lastName}`} submitText="Guardar cambios" busy={busy} error={error} onClose={onClose}
      onSubmit={async (event) => {
        const form = readForm(event);
        const changes = {
          firstName: form.text('firstName'),
          lastName: form.text('lastName'),
          phone: form.optional('phone'),
          role,
          isActive: isMine || form.checked('isActive'),
          specialtyIds: form.numbers('specialtyIds'),
        };
        if (await run(() => send('PUT', `admin/usuarios/${account.id}`, changes), 'Cambios guardados')) onClose();
      }}>
      <div className="grid gap-4 sm:grid-cols-2">
        <TextField label="Nombre" name="firstName" defaultValue={account.firstName} />
        <TextField label="Apellido" name="lastName" defaultValue={account.lastName} />
        <TextField label="Teléfono" name="phone" type="tel" required={false} defaultValue={account.phone ?? ''} />
        <RoleSelect role={role} onChange={setRole} disabled={isMine} />
      </div>
      {role === 'Mecanico' && <SpecialtyChecks selected={account.specialtyIds} />}
      {!isMine && (
        <label className="flex items-start gap-2">
          <input type="checkbox" name="isActive" defaultChecked={account.isActive} className="mt-1 size-4 accent-action" />
          <span>Cuenta activa<span className="block text-sm text-steel">Si la desactivas, la persona no puede entrar. Su trabajo se conserva.</span></span>
        </label>
      )}
    </FormDialog>
  );
}
