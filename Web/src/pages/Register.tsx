import type { FormEvent } from 'react';
import { Link, Navigate, useLocation } from 'react-router-dom';
import { AuthScreen } from '../components/AuthScreen';
import { Button } from '../components/Button';
import { Alert } from '../components/Feedback';
import { TextField } from '../components/Field';
import { exchange, send } from '../lib/api';
import { readForm } from '../lib/form';
import { today } from '../lib/format';
import { openSession, useSessionState, type SessionResponse } from '../lib/session';
import type { GoogleProfile } from '../lib/types';
import { useAction } from '../lib/useAction';

const MIN_PASSWORD = 8;

interface GoogleSignUp {
  accessToken: string;
  profile: GoogleProfile;
}

export function Register() {
  const { status } = useSessionState();
  // Quien entra con Google por primera vez llega aquí con su nombre y su correo ya confirmados.
  const google: GoogleSignUp | null = useLocation().state;
  const { run, busy, error, setError } = useAction();

  if (status !== 'out') return <Navigate to="/" replace />;

  const register = (event: FormEvent<HTMLFormElement>) => {
    const form = readForm(event);
    const person = {
      firstName: form.text('firstName'),
      lastName: form.text('lastName'),
      phone: form.text('phone'),
      dateOfBirth: form.text('dateOfBirth'),
    };
    if (google) {
      const { accessToken } = google;
      void run(async () => {
        await send('POST', 'auth/register-google', { ...person, accessToken });
        const { session } = await exchange<{ session: SessionResponse }>('auth/google', { accessToken });
        openSession(session);
      });
      return;
    }

    const credentials = { email: form.text('email'), password: form.password('password') };
    if (credentials.password !== form.password('confirmation')) {
      setError('Las dos contraseñas no son iguales.');
      return;
    }
    void run(async () => {
      await send('POST', 'auth/register-public', { ...person, ...credentials });
      openSession(await exchange<SessionResponse>('auth/login', credentials));
    });
  };

  return (
    <AuthScreen title="Crea tu cuenta">
      <form onSubmit={register} className="grid gap-4 sm:grid-cols-2">
        <TextField label="Nombre" name="firstName" autoComplete="given-name" defaultValue={google?.profile.firstName} />
        <TextField label="Apellido" name="lastName" autoComplete="family-name" defaultValue={google?.profile.lastName} />
        <TextField label="Teléfono" name="phone" type="tel" autoComplete="tel" />
        <TextField label="Fecha de nacimiento" name="dateOfBirth" type="date" max={today()} autoComplete="bday" />
        {google ? (
          <TextField label="Correo" value={google.profile.email} readOnly className="sm:col-span-2" hint="Confirmado por Google." />
        ) : (
          <>
            <TextField label="Correo" name="email" type="email" autoComplete="username" className="sm:col-span-2" />
            <TextField label="Contraseña" name="password" type="password" minLength={MIN_PASSWORD} autoComplete="new-password"
              hint={`Mínimo ${MIN_PASSWORD} caracteres.`} />
            <TextField label="Repite la contraseña" name="confirmation" type="password" autoComplete="new-password" />
          </>
        )}
        {error && <div className="sm:col-span-2"><Alert>{error}</Alert></div>}
        <Button type="submit" busy={busy} busyText="Creando la cuenta" className="sm:col-span-2">Crear cuenta</Button>
      </form>
      <p className="mt-8 border-t border-line pt-5">
        ¿Ya tienes cuenta? <Link to="/entrar" className="font-medium text-action underline underline-offset-4">Entra aquí</Link>
      </p>
    </AuthScreen>
  );
}
