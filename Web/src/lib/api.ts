import { getAccessToken, refreshSession } from './session';

export class ApiError extends Error {}

const NO_CONNECTION = 'No hay conexión con el servidor. Revisa que esté encendido e inténtalo de nuevo.';

async function request(method: string, path: string, body?: unknown, signal?: AbortSignal): Promise<Response> {
  const send = () => {
    const headers = new Headers();
    const token = getAccessToken();
    if (token) headers.set('Authorization', `Bearer ${token}`);
    if (body !== undefined) headers.set('Content-Type', 'application/json');
    return fetch(`/api/${path}`, { method, headers, body: body === undefined ? undefined : JSON.stringify(body), signal });
  };

  let response: Response;
  try {
    response = await send();
    if (response.status === 401 && getAccessToken() && (await refreshSession())) response = await send();
  } catch (error) {
    if (signal?.aborted) throw error;
    throw new ApiError(NO_CONNECTION);
  }
  if (!response.ok) throw new ApiError(await readMessage(response));
  return response;
}

async function readMessage(response: Response): Promise<string> {
  try {
    const body: { message?: string } = await response.json();
    if (body.message) return body.message;
  } catch {
    // Un proxy puede contestar con HTML; se usa el mensaje de abajo.
  }
  return response.status >= 502 ? NO_CONNECTION : `El servidor respondió con un error (${response.status}).`;
}

export async function get<T>(path: string, signal?: AbortSignal): Promise<T> {
  const response = await request('GET', path, undefined, signal);
  const data: T = await response.json();
  return data;
}

/** Envía datos y espera una respuesta con contenido. */
export async function exchange<T>(path: string, body: unknown): Promise<T> {
  const response = await request('POST', path, body);
  const data: T = await response.json();
  return data;
}

export async function send(method: 'POST' | 'PUT' | 'DELETE', path: string, body?: unknown): Promise<void> {
  await request(method, path, body);
}

type QueryValue = string | number | boolean | readonly string[] | null | undefined;

/** Arma la ruta con sus parámetros y omite los vacíos. */
export function withQuery(path: string, values: Record<string, QueryValue>): string {
  const params = new URLSearchParams();
  for (const [name, value] of Object.entries(values)) {
    if (value === null || value === undefined || value === '' || value === false) continue;
    if (typeof value === 'object') value.forEach((item) => params.append(name, item));
    else params.set(name, String(value));
  }
  const query = params.toString();
  return query ? `${path}?${query}` : path;
}

export const messageOf = (error: unknown) =>
  error instanceof ApiError ? error.message : 'Algo falló en la página. Recárgala e inténtalo de nuevo.';
