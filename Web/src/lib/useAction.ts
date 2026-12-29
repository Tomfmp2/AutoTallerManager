import { useState } from 'react';
import { messageOf } from './api';
import { useToast } from '../components/Toast';

/** Ejecuta un cambio y guarda si está en curso y por qué falló. */
export function useAction() {
  const notify = useToast();
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string>();

  const run = async (work: () => Promise<unknown>, done?: string): Promise<boolean> => {
    setBusy(true);
    setError(undefined);
    try {
      await work();
      if (done) notify(done);
      return true;
    } catch (failure) {
      setError(messageOf(failure));
      return false;
    } finally {
      setBusy(false);
    }
  };

  return { busy, error, run, setError };
}
