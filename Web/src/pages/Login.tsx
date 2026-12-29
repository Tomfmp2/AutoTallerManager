import type { FormEvent } from 'react';
import { Link, Navigate, useLocation, useNavigate } from 'react-router-dom';
import { AuthScreen } from '../components/AuthScreen';
import { Button } from '../components/Button';
import { Alert } from '../components/Feedback';
import { TextField } from '../components/Field';
import { GoogleButton } from '../components/GoogleButton';
import { exchange } from '../lib/api';
import { readForm } from '../lib/form';
import { openSession, useSessionState, type SessionResponse } from '../lib/session';
import type { GoogleProfile } from '../lib/types';
import { useAction } from '../lib/useAction';

export function Login() {
  const { status } = useSessionState();
  const location = useLocation();
  const navigate = useNavigate();
  const { run, busy, error, setError } = useAction();

  if (status === 'restoring') return <Navigate to="/" replace />;
  if (status === 'in') return <Navigate to={location.state?.from ?? '/'} replace />;

  const signIn = (event: FormEvent<HTMLFormElement>) => {
    const form = readForm(event);
    void run(async () => {
      openSession(await exchange<SessionResponse>('auth/login', { email: form.text('email'), password: form.password('password') }));
    });
  };

  const signInWithGoogle = (accessToken: string) =>
    run(async () => {
      const { session, profile } = await exchange<{ session: SessionResponse | null; profile: GoogleProfile | null }>('auth/google', { accessToken });
      if (session) openSession(session);
      else navigate('/registro', { state: { accessToken, profile } });
    });

  return (
    <AuthScreen title="Entra a tu cuenta">
      <form onSubmit={signIn} className="space-y-4">
        <TextField label="Correo" name="email" type="email" autoComplete="username" />
        <TextField label="Contraseña" name="password" type="password" autoComplete="current-password" />
        {error && <Alert>{error}</Alert>}
        <Button type="submit" busy={busy} busyText="Entrando" className="w-full">Entrar</Button>
      </form>
      <div className="mt-3"><GoogleButton onToken={signInWithGoogle} onError={setError} /></div>
      <p className="mt-8 border-t border-line pt-5">
        ¿Es tu primera vez? <Link to="/registro" className="font-medium text-action underline underline-offset-4">Crea una cuenta de cliente</Link>
      </p>
    </AuthScreen>
  );
}
