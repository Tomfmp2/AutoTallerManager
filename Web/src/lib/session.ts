import { useSyncExternalStore } from 'react';

export type Role = 'Admin' | 'Recepcionista' | 'Mecanico' | 'Contador' | 'Cliente';

export interface Session {
  userId: number;
  nombre: string;
  email: string;
  rol: Role;
  esJefeTaller: boolean;
}

export interface SessionResponse extends Session {
  token: string;
}

type State = { status: 'restoring' } | { status: 'out' } | { status: 'in'; session: Session };

// Solo dice que hubo una sesión, para no pedir una renovación inútil en la primera visita.
const SESSION_HINT = 'autotaller:sesion';

// El token vive en memoria y el de renovación en una cookie HttpOnly: ninguno queda al alcance de otro script.
let accessToken: string | null = null;
let state: State = { status: localStorage.getItem(SESSION_HINT) ? 'restoring' : 'out' };
const listeners = new Set<() => void>();

function setState(next: State) {
  state = next;
  listeners.forEach((notify) => notify());
}

export const getAccessToken = () => accessToken;

export function openSession({ token, ...session }: SessionResponse) {
  accessToken = token;
  localStorage.setItem(SESSION_HINT, '1');
  setState({ status: 'in', session });
}

export function closeSession() {
  accessToken = null;
  localStorage.removeItem(SESSION_HINT);
  setState({ status: 'out' });
}

let refreshing: Promise<boolean> | null = null;

/** Pide un token nuevo. Devuelve false si hay que volver a entrar; lanza un error si no hay conexión. */
export function refreshSession(): Promise<boolean> {
  refreshing ??= withTabLock(requestRefresh).finally(() => {
    refreshing = null;
  });
  return refreshing;
}

async function requestRefresh(): Promise<boolean> {
  const response = await fetch('/api/auth/refresh', { method: 'POST' });
  if (response.ok) {
    const session: SessionResponse = await response.json();
    openSession(session);
    return true;
  }
  if (response.status !== 401) throw new Error(`La renovación respondió ${response.status}`);
  closeSession();
  return false;
}

// Cada token de renovación sirve una vez: dos pestañas no pueden gastar el mismo.
function withTabLock(work: () => Promise<boolean>): Promise<boolean> {
  return 'locks' in navigator ? navigator.locks.request(SESSION_HINT, work) : work();
}

window.addEventListener('storage', (event) => {
  if (event.key === SESSION_HINT && event.newValue === null) closeSession();
});

function subscribe(listener: () => void) {
  listeners.add(listener);
  return () => {
    listeners.delete(listener);
  };
}

export const useSessionState = () => useSyncExternalStore(subscribe, () => state);

/** Sesión de quien está usando la página. Solo dentro de las rutas que la exigen. */
export function useSession(): Session {
  const current = useSessionState();
  if (current.status !== 'in') throw new Error('Esta pantalla necesita una sesión.');
  return current.session;
}

export const frontDesk: readonly Role[] = ['Admin', 'Recepcionista'];
export const billing: readonly Role[] = [...frontDesk, 'Contador'];

export const roleLabels: Record<Role, string> = {
  Admin: 'Administración',
  Recepcionista: 'Recepción',
  Mecanico: 'Mecánico',
  Contador: 'Contabilidad',
  Cliente: 'Cliente',
};
