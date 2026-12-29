import {
  Car, ChartColumn, ClipboardCheck, ClipboardList, History, House, LogOut, Menu, Package, Receipt, UserCog, UserRound, Users, Wrench, X,
  type LucideIcon,
} from 'lucide-react';
import { useEffect, useRef, useState } from 'react';
import { NavLink, Outlet, useLocation } from 'react-router-dom';
import { send } from '../lib/api';
import { closeSession, roleLabels, useSession, type Session } from '../lib/session';
import { BrandPlate } from './Plate';

interface MenuItem {
  to: string;
  label: string;
  icon: LucideIcon;
}

const account: MenuItem = { to: '/cuenta', label: 'Mi cuenta', icon: UserRound };

const frontDeskMenu: MenuItem[] = [
  { to: '/ordenes', label: 'Órdenes', icon: ClipboardList },
  { to: '/facturas', label: 'Facturas', icon: Receipt },
  { to: '/clientes', label: 'Clientes', icon: Users },
  { to: '/vehiculos', label: 'Vehículos', icon: Car },
  { to: '/repuestos', label: 'Repuestos', icon: Package },
  { to: '/mecanicos', label: 'Mecánicos', icon: Wrench },
];

function menuFor({ rol, esJefeTaller }: Session): MenuItem[] {
  switch (rol) {
    case 'Admin':
      return [
        { to: '/', label: 'Resumen', icon: ChartColumn },
        ...frontDeskMenu,
        { to: '/usuarios', label: 'Usuarios', icon: UserCog },
        { to: '/cambios', label: 'Historial de cambios', icon: History },
        account,
      ];
    case 'Recepcionista':
      return [{ to: '/', label: 'Hoy', icon: House }, ...frontDeskMenu, account];
    case 'Mecanico':
      return [
        ...(esJefeTaller ? [{ to: '/revisiones', label: 'Revisiones', icon: ClipboardCheck }] : []),
        { to: '/trabajo', label: 'Mi trabajo', icon: Wrench },
        account,
      ];
    case 'Contador':
      return [{ to: '/facturas', label: 'Facturas', icon: Receipt }, account];
    case 'Cliente':
      return [
        { to: '/', label: 'Inicio', icon: House },
        { to: '/mis-vehiculos', label: 'Mis vehículos', icon: Car },
        { to: '/historial', label: 'Historial', icon: History },
        account,
      ];
  }
}

export function AppLayout() {
  const session = useSession();
  const { pathname } = useLocation();
  const [menuOpen, setMenuOpen] = useState(false);
  const content = useRef<HTMLElement>(null);

  useEffect(() => {
    setMenuOpen(false);
    content.current?.scrollTo(0, 0);
  }, [pathname]);

  const signOut = async () => {
    // Aunque el servidor no conteste, en este equipo la sesión se cierra.
    await send('POST', 'auth/logout').catch(() => undefined);
    closeSession();
  };

  return (
    <div className="flex h-dvh flex-col lg:flex-row">
      <a href="#contenido" className="sr-only focus:not-sr-only focus:fixed focus:top-2 focus:left-2 focus:z-50 focus:bg-paper focus:p-3">
        Saltar al contenido
      </a>
      <div className="on-dark flex shrink-0 items-center justify-between bg-ink px-4 py-3 text-white lg:hidden">
        <BrandPlate />
        <button type="button" onClick={() => setMenuOpen(!menuOpen)} aria-expanded={menuOpen} aria-controls="menu"
          className="flex items-center gap-2 rounded-control px-3 py-2">
          {menuOpen ? <X aria-hidden className="size-5" /> : <Menu aria-hidden className="size-5" />} Menú
        </button>
      </div>
      <aside id="menu" className={`on-dark shrink-0 flex-col overflow-y-auto bg-ink text-white lg:flex lg:w-60 ${menuOpen ? 'flex flex-1' : 'hidden'}`}>
        <div className="hidden px-5 pt-6 pb-4 lg:block"><BrandPlate /></div>
        <nav aria-label="Secciones" className="flex-1 px-3 py-3">
          <ul className="space-y-1">
            {menuFor(session).map(({ to, label, icon: Icon }) => (
              <li key={to}>
                <NavLink to={to} end={to === '/'}
                  className={({ isActive }) => `flex items-center gap-3 rounded-control px-3 py-2.5 transition-colors ${
                    isActive ? 'bg-ink-soft font-semibold' : 'text-slate-300 hover:bg-ink-soft hover:text-white'}`}>
                  <Icon aria-hidden className="size-5" />
                  {label}
                </NavLink>
              </li>
            ))}
          </ul>
        </nav>
        <div className="border-t border-ink-soft px-6 py-4">
          <p className="font-medium">{session.nombre}</p>
          <p className="text-sm text-slate-300">{session.esJefeTaller ? 'Jefe de taller' : roleLabels[session.rol]}</p>
          <button type="button" onClick={signOut} className="mt-3 flex items-center gap-2 rounded-control text-slate-300 hover:text-white">
            <LogOut aria-hidden className="size-4" /> Cerrar sesión
          </button>
        </div>
      </aside>
      <main id="contenido" ref={content} tabIndex={-1} className={`min-w-0 flex-1 overflow-y-auto outline-none ${menuOpen ? 'hidden lg:block' : ''}`}>
        <Outlet />
      </main>
    </div>
  );
}
