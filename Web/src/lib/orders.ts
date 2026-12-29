import type { InvoiceStatus } from './types';

export type Tone = 'idle' | 'info' | 'wait' | 'go' | 'stop';

export type OrderStatus =
  | 'Pendiente'
  | 'Programada'
  | 'EnRevision'
  | 'DiagnosticoCompletado'
  | 'EsperandoAprobacionCliente'
  | 'EsperandoPago'
  | 'EnProceso'
  | 'Completada'
  | 'Entregada'
  | 'Cancelada'
  | 'Incumplimiento';

interface StatusInfo {
  label: string;
  tone: Tone;
  /** Parada del recorrido en la que está. Es null si la orden se cerró antes de llegar. */
  stop: number | null;
  /** Qué falta para seguir, contado al personal. */
  staff: string;
  /** Lo mismo, contado al dueño del carro. */
  owner: string;
}

export const orderStops = ['Cita', 'Diagnóstico', 'Factura', 'Pago', 'Reparación', 'Listo', 'Entrega'] as const;

export const orderStatuses: Record<OrderStatus, StatusInfo> = {
  Pendiente: {
    label: 'Pendiente', tone: 'wait', stop: 0,
    staff: 'El jefe de taller debe asignar un mecánico para confirmar la cita.',
    owner: 'Pediste la cita. Te avisamos cuando el taller la confirme.',
  },
  Programada: {
    label: 'Programada', tone: 'info', stop: 0,
    staff: 'El mecánico asignado debe revisar el vehículo y enviar su diagnóstico.',
    owner: 'Tu cita está confirmada. Te esperamos en el taller.',
  },
  EnRevision: {
    label: 'En revisión', tone: 'info', stop: 1,
    staff: 'El jefe de taller debe aprobar el diagnóstico del mecánico.',
    owner: 'Ya revisamos el carro. El jefe de taller está confirmando el diagnóstico.',
  },
  DiagnosticoCompletado: {
    label: 'Diagnóstico listo', tone: 'wait', stop: 1,
    staff: 'Recepción debe generar la factura para enviarla al cliente.',
    owner: 'El diagnóstico está listo. En breve te llega la factura.',
  },
  EsperandoAprobacionCliente: {
    label: 'Por aprobar', tone: 'wait', stop: 2,
    staff: 'El cliente debe aprobar o rechazar la factura.',
    owner: 'Revisa la factura. No empezamos hasta que la apruebes.',
  },
  EsperandoPago: {
    label: 'Esperando pago', tone: 'wait', stop: 3,
    staff: 'El cliente aprobó la factura. Falta registrar el pago.',
    owner: 'Aprobaste la factura. Paga en recepción para que empecemos.',
  },
  EnProceso: {
    label: 'En proceso', tone: 'info', stop: 4,
    staff: 'El pago está registrado y el vehículo está en reparación.',
    owner: 'Estamos trabajando en tu carro.',
  },
  Completada: {
    label: 'Completada', tone: 'go', stop: 5,
    staff: 'El trabajo terminó. Falta entregar el vehículo al cliente.',
    owner: 'Tu carro está listo. Puedes recogerlo.',
  },
  Entregada: {
    label: 'Entregada', tone: 'idle', stop: 6,
    staff: 'El vehículo volvió con su dueño.',
    owner: 'Recogiste tu carro.',
  },
  Cancelada: {
    label: 'Cancelada', tone: 'stop', stop: null,
    staff: 'La orden se canceló.',
    owner: 'Esta orden se canceló.',
  },
  Incumplimiento: {
    label: 'No asistió', tone: 'stop', stop: null,
    staff: 'El cliente no llegó a la cita.',
    owner: 'No llegaste a esta cita. Puedes pedir otra.',
  },
};

const closed: readonly OrderStatus[] = ['Entregada', 'Cancelada', 'Incumplimiento'];
export const isClosed = (status: OrderStatus) => closed.includes(status);

const cancellable: readonly OrderStatus[] = [
  'Pendiente', 'Programada', 'EnRevision', 'DiagnosticoCompletado', 'EsperandoAprobacionCliente', 'EsperandoPago',
];
export const canCancel = (status: OrderStatus) => cancellable.includes(status);

export interface Stage {
  id: string;
  label: string;
  statuses: readonly OrderStatus[];
}

/** Grupos con los que recepción filtra las órdenes. */
export const stages: readonly Stage[] = [
  { id: 'todas', label: 'Todas', statuses: [] },
  { id: 'citas', label: 'Citas', statuses: ['Pendiente', 'Programada'] },
  { id: 'diagnostico', label: 'En diagnóstico', statuses: ['EnRevision'] },
  { id: 'facturar', label: 'Por facturar', statuses: ['DiagnosticoCompletado'] },
  { id: 'aprobar', label: 'Por aprobar', statuses: ['EsperandoAprobacionCliente'] },
  { id: 'cobrar', label: 'Por cobrar', statuses: ['EsperandoPago'] },
  { id: 'reparacion', label: 'En reparación', statuses: ['EnProceso'] },
  { id: 'entregar', label: 'Por entregar', statuses: ['Completada'] },
  { id: 'cerradas', label: 'Cerradas', statuses: closed },
];

export const invoiceStatuses: Record<InvoiceStatus, { label: string; tone: Tone }> = {
  PendienteAprobacion: { label: 'Por aprobar', tone: 'wait' },
  AprobadaPorCliente: { label: 'Por cobrar', tone: 'wait' },
  Pagada: { label: 'Pagada', tone: 'go' },
  Rechazada: { label: 'Rechazada', tone: 'stop' },
  Anulada: { label: 'Anulada', tone: 'idle' },
};
