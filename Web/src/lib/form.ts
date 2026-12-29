import type { FormEvent } from 'react';

/** Lee los campos de un formulario por su nombre. */
export function readForm(event: FormEvent<HTMLFormElement>) {
  event.preventDefault();
  const data = new FormData(event.currentTarget);
  const text = (name: string) => {
    const value = data.get(name);
    return typeof value === 'string' ? value.trim() : '';
  };
  return {
    text,
    /** Sin recortar: un espacio también puede ser parte de una contraseña. */
    password: (name: string) => String(data.get(name) ?? ''),
    optional: (name: string) => text(name) || null,
    number: (name: string) => Number(text(name)),
    numbers: (name: string) => data.getAll(name).map(Number),
    checked: (name: string) => data.has(name),
  };
}
