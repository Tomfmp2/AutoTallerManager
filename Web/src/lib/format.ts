const TIME_ZONE = 'America/Bogota';

const moneyFormat = new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP', maximumFractionDigits: 0 });
const numberFormat = new Intl.NumberFormat('es-CO');
const dateFormat = new Intl.DateTimeFormat('es-CO', { day: 'numeric', month: 'short', year: 'numeric', timeZone: TIME_ZONE });
const dateTimeFormat = new Intl.DateTimeFormat('es-CO', {
  weekday: 'short', day: 'numeric', month: 'short', hour: 'numeric', minute: '2-digit', timeZone: TIME_ZONE,
});
const isoDateFormat = new Intl.DateTimeFormat('en-CA', { timeZone: TIME_ZONE });

export const money = (value: number) => moneyFormat.format(value);
export const number = (value: number) => numberFormat.format(value);
export const date = (value: string) => dateFormat.format(new Date(value));
export const dateTime = (value: string) => dateTimeFormat.format(new Date(value));
/** La fecha de hoy en el taller, como la pide un campo de fecha: 2027-01-31. */
export const today = () => isoDateFormat.format(new Date());

export const hours = (value: number) => `${numberFormat.format(value)} ${value === 1 ? 'hora' : 'horas'}`;

export function elapsed(from: string, to: number): string {
  const minutes = Math.max(0, Math.floor((to - new Date(from).getTime()) / 60_000));
  const whole = Math.floor(minutes / 60);
  return whole > 0 ? `${whole} h ${minutes % 60} min` : `${minutes} min`;
}
