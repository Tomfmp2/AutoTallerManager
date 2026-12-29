import type { ReactNode } from 'react';
import { NavLink } from 'react-router-dom';
import { dateTime } from '../lib/format';
import type { Order } from '../lib/types';
import { Plate } from './Plate';
import { OrderBadge } from './Status';

/** Lista a la izquierda y ficha a la derecha; en el teléfono se ve una a la vez. */
export function OrderDesk({ list, detail, showDetail }: { list: ReactNode; detail: ReactNode; showDetail: boolean }) {
  return (
    <div className="grid items-start gap-6 lg:grid-cols-[20rem_1fr]">
      <div className={showDetail ? 'hidden lg:block' : ''}>{list}</div>
      <div className={showDetail ? '' : 'hidden lg:block'}>{detail}</div>
    </div>
  );
}

export function OrderLinks({ orders, to }: { orders: Order[]; to: (order: Order) => string }) {
  return (
    <ul className="divide-y divide-line overflow-hidden rounded-panel border border-line bg-paper">
      {orders.map((order) => (
        <li key={order.id}>
          <NavLink to={to(order)} className={({ isActive }) => `block border-l-4 px-4 py-3 ${isActive ? 'border-action bg-info-soft/50' : 'border-transparent hover:bg-floor'}`}>
            <span className="flex items-center justify-between gap-3">
              <Plate text={order.vehiclePlaca} />
              <OrderBadge status={order.estado} />
            </span>
            <span className="mt-2 block font-medium">{order.tipoServicio}</span>
            <span className="block text-sm text-steel">{order.vehiculoNombre}</span>
            {order.fechaProgramada && <span className="block text-sm text-steel">{dateTime(order.fechaProgramada)}</span>}
          </NavLink>
        </li>
      ))}
    </ul>
  );
}

export function OrderHeading({ order, children }: { order: Order; children?: ReactNode }) {
  return (
    <div className="flex flex-wrap items-center gap-x-5 gap-y-3">
      <Plate text={order.vehiclePlaca} size="lg" />
      <div className="min-w-48 flex-1">
        <p className="text-xl font-semibold">{order.vehiculoNombre}</p>
        <p className="text-steel">{order.tipoServicio}, <span className="whitespace-nowrap">orden {order.numeroOrden}</span></p>
      </div>
      {children ?? <OrderBadge status={order.estado} />}
    </div>
  );
}
