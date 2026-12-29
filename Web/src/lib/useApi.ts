import { useCallback, useEffect, useState } from 'react';
import { get, messageOf } from './api';

interface Options {
  /** Vuelve a pedir los datos cada tantos milisegundos mientras la pestaña esté a la vista. */
  pollMs?: number;
  /** Al cambiar de página o de búsqueda deja la lista anterior hasta que llegue la nueva. */
  keepPrevious?: boolean;
}

interface Loaded<T> {
  path: string | null;
  data?: T;
  error?: string;
}

export interface Resource<T> {
  data: T | undefined;
  error: string | undefined;
  loading: boolean;
  /** Los datos que se ven son de la consulta anterior. */
  stale: boolean;
  reload: () => void;
}

/** Lee de la API. Con `path` en null no pide nada. */
export function useApi<T>(path: string | null, { pollMs, keepPrevious = false }: Options = {}): Resource<T> {
  const [loaded, setLoaded] = useState<Loaded<T>>({ path: null });
  const [version, setVersion] = useState(0);
  const reload = useCallback(() => setVersion((current) => current + 1), []);

  useEffect(() => {
    if (path === null) return;
    const controller = new AbortController();
    get<T>(path, controller.signal)
      .then((data) => setLoaded({ path, data }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return;
        setLoaded((previous) => ({ path, data: previous.path === path ? previous.data : undefined, error: messageOf(error) }));
      });
    return () => controller.abort();
  }, [path, version]);

  useEffect(() => {
    if (!pollMs) return;
    const timer = setInterval(() => {
      if (!document.hidden) reload();
    }, pollMs);
    return () => clearInterval(timer);
  }, [pollMs, reload]);

  const isCurrent = loaded.path === path;
  const data = isCurrent || keepPrevious ? loaded.data : undefined;
  const error = isCurrent ? loaded.error : undefined;
  return { data, error, loading: path !== null && data === undefined && error === undefined, stale: !isCurrent, reload };
}
