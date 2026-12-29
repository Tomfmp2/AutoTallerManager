import { useRef } from 'react';
import { Button } from '../components/Button';
import { Alert, Load } from '../components/Feedback';
import { TextField } from '../components/Field';
import { Facts, Page, Panel } from '../components/Page';
import { exchange } from '../lib/api';
import { readForm } from '../lib/form';
import { date } from '../lib/format';
import { openSession, roleLabels, useSession, type SessionResponse } from '../lib/session';
import type { Profile } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';

const MIN_PASSWORD = 8;

export function Account() {
  const session = useSession();
  return (
    <Page title="Mi cuenta">
      <div className="grid items-start gap-6 lg:grid-cols-2">
        <Panel title="Mis datos">
          {session.rol === 'Cliente' ? (
            <CustomerFacts />
          ) : (
            <Facts items={[
              ['Nombre', session.nombre],
              ['Correo', session.email],
              ['Cargo', session.esJefeTaller ? 'Jefe de taller' : roleLabels[session.rol]],
            ]} />
          )}
          <p className="mt-5 text-steel">
            {session.rol === 'Cliente' ? 'Para corregir un dato, pídelo en recepción.' : 'Para corregir un dato, pídelo al administrador.'}
          </p>
        </Panel>
        <PasswordPanel />
      </div>
    </Page>
  );
}

function CustomerFacts() {
  const profile = useApi<Profile>('cliente/perfil');
  return (
    <Load resource={profile}>
      {({ firstName, lastName, email, phone, dateOfBirth, memberSince }) => (
        <Facts items={[
          ['Nombre', `${firstName} ${lastName}`],
          ['Correo', email],
          ['Teléfono', phone],
          ['Fecha de nacimiento', dateOfBirth && date(`${dateOfBirth.slice(0, 10)}T12:00:00Z`)],
          ['Cliente desde', date(memberSince)],
        ]} />
      )}
    </Load>
  );
}

function PasswordPanel() {
  const { run, busy, error, setError } = useAction();
  const form = useRef<HTMLFormElement>(null);
  return (
    <Panel title="Cambiar la contraseña">
      <form ref={form} className="space-y-4" onSubmit={async (event) => {
        const values = readForm(event);
        const newPassword = values.password('newPassword');
        if (newPassword !== values.password('confirmation')) {
          setError('Las dos contraseñas nuevas no son iguales.');
          return;
        }
        const body = { currentPassword: values.password('currentPassword'), newPassword };
        const changed = await run(async () => openSession(await exchange<SessionResponse>('auth/password', body)), 'Contraseña cambiada');
        if (changed) form.current?.reset();
      }}>
        <TextField label="Contraseña actual" name="currentPassword" type="password" autoComplete="current-password" />
        <TextField label="Contraseña nueva" name="newPassword" type="password" minLength={MIN_PASSWORD} autoComplete="new-password"
          hint={`Mínimo ${MIN_PASSWORD} caracteres. Se cierra la sesión en los demás equipos.`} />
        <TextField label="Repite la contraseña nueva" name="confirmation" type="password" autoComplete="new-password" />
        {error && <Alert>{error}</Alert>}
        <Button type="submit" busy={busy} busyText="Cambiando">Cambiar contraseña</Button>
      </form>
    </Panel>
  );
}
