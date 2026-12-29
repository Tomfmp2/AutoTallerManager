import type { OrderStatus } from './orders';
import type { Role } from './session';

export interface Page<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

export interface Option {
  id: number;
  nombre: string;
}

export interface ServiceType {
  id: number;
  name: string;
  estimatedDurationHours: number;
  pricePerHour: number;
}

export interface VehicleCatalogs {
  brands: { id: number; name: string }[];
  models: { id: number; brandId: number; name: string }[];
  colors: { id: number; name: string }[];
}

export interface OrderPart {
  partId: number;
  codigo: string;
  descripcion: string;
  cantidad: number;
}

export interface Order {
  id: number;
  numeroOrden: string;
  estado: OrderStatus;
  vehiclePlaca: string | null;
  vehiculoNombre: string;
  clienteNombre: string | null;
  tipoServicio: string;
  montoEstimado: number;
  mecanicoId: number | null;
  mecanicoNombre: string | null;
  descripcion: string | null;
  trabajoRealizado: string | null;
  fechaIngreso: string;
  fechaProgramada: string | null;
  fechaInicio: string | null;
  fechaEntregaEstimada: string | null;
  fechaEntrega: string | null;
  facturaId: number | null;
  estadoFactura: InvoiceStatus | null;
  totalFactura: number | null;
  repuestos: OrderPart[];
}

export interface Report {
  id: number;
  texto: string;
  esDiagnostico: boolean;
  horasEstimadas: number | null;
  fecha: string;
  autor: string | null;
  repuestos: { partId: number; descripcion: string; cantidad: number; precioUnitario: number }[];
}

export type InvoiceStatus = 'PendienteAprobacion' | 'AprobadaPorCliente' | 'Rechazada' | 'Pagada' | 'Anulada';

export interface Invoice {
  id: number;
  numeroFactura: string;
  ordenServicioId: number;
  numeroOrden: string;
  clienteNombre: string | null;
  vehiclePlaca: string | null;
  vehiculoNombre: string;
  fechaFactura: string;
  estadoPago: InvoiceStatus;
  metodoPago: string | null;
  manoDeObra: number;
  montoRepuestos: number;
  subtotal: number;
  iva: number;
  total: number;
  detalles: { concepto: string; cantidad: number; precioUnitario: number; subtotal: number }[];
}

export interface InvoiceSearch {
  facturas: Page<Invoice>;
  cobrado: number;
  porCobrar: number;
}

export interface Customer {
  id: number;
  nombre: string;
  telefono: string | null;
  correo: string | null;
  direccion: string | null;
  totalVehiculos: number;
  createdAt: string;
}

export interface Vehicle {
  id: number;
  placa: string | null;
  vin: string | null;
  marca: string;
  modelo: string;
  anio: number;
  color: string;
  kilometraje: number;
  notas: string | null;
  propietarioActual: string | null;
  totalOrdenesServicio: number;
}

export interface OwnVehicle {
  id: number;
  marca: string;
  modelo: string;
  anio: number;
  color: string;
  placa: string | null;
  kilometraje: number;
  estadoOrdenActiva: OrderStatus | null;
}

export interface Part {
  id: number;
  codigo: string;
  descripcion: string;
  marca: string | null;
  ubicacion: string | null;
  precioUnitario: number;
  partCategoryId: number;
  categoria: string;
  stockActual: number;
  stockMinimo: number;
  bajoMinimo: boolean;
}

export interface Mechanic {
  id: number;
  nombre: string;
  correo: string | null;
  telefono: string | null;
  especialidades: string[];
  ordenesActivas: number;
}

export interface ReceptionStats {
  todayAppointments: number;
  pendingAppointments: number;
  toInvoice: number;
  toCollect: number;
  inProgress: number;
  toDeliver: number;
  totalClients: number;
}

export interface ChartPoint {
  name: string;
  value: number;
}

export interface AdminStats {
  totalUsers: number;
  totalVehicles: number;
  totalAppointments: number;
  totalRevenue: number;
  partsBelowMinimum: number;
  appointmentsByDay: ChartPoint[];
  appointmentsByWeek: ChartPoint[];
  appointmentsByMonth: ChartPoint[];
  appointmentsByYear: ChartPoint[];
}

export interface Account {
  id: number;
  email: string;
  role: Role;
  firstName: string;
  lastName: string;
  phone: string | null;
  isActive: boolean;
  lastLoginDate: string | null;
  specialtyIds: number[];
}

export interface Change {
  id: number;
  fecha: string;
  usuario: string | null;
  accion: 'CREATE' | 'UPDATE' | 'DELETE';
  entidad: string;
  registroId: number;
  campos: { campo: string; antes: string | null; despues: string | null }[];
}

export interface Notification {
  id: number;
  title: string;
  message: string;
  createdAt: string;
}

export interface Profile {
  firstName: string;
  lastName: string;
  email: string;
  phone: string | null;
  dateOfBirth: string | null;
  memberSince: string;
}

export interface GoogleProfile {
  email: string;
  firstName: string;
  lastName: string;
}
