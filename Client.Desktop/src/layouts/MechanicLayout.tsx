import { Outlet, NavLink, useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { LogOut, Wrench, Settings, Car, ClipboardList } from '../components/icons';
import { useEffect, useState } from 'react';
import LanguageSwitcher from '../components/LanguageSwitcher';
import NotificationDropdown from '../components/NotificationDropdown';

const API = 'http://localhost:5219';

export default function MechanicLayout() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const email = localStorage.getItem('userEmail') || 'Mecánico';
  const displayName = email.includes('@') ? email.split('@')[0] : email;

  const [isJefeTaller, setIsJefeTaller] = useState(false);

  useEffect(() => {
    const role = localStorage.getItem('userRole');
    if (role !== 'Mecanico' && role !== 'Mecánico' && role !== 'Admin' && role !== 'Administrador') {
      navigate('/login');
      return;
    }

    // Verificar si es Jefe de Taller desde localStorage primero (fast path)
    // y luego verificar desde el backend (fuente de verdad)
    const token = localStorage.getItem('token');
    if (!token) { navigate('/login'); return; }

    // Intentar desde localStorage primero
    try {
      const cached = JSON.parse(localStorage.getItem('userSpecialties') || '[]');
      if (cached.length > 0) {
        const isJefe = cached.some((s: string) =>
          s.toLowerCase().includes('jefe')
        );
        setIsJefeTaller(isJefe);
        return; // Si ya hay datos en cache, usarlos
      }
    } catch (_) {}

    // Si no hay cache (sesión antigua), consultar el backend
    fetch(`${API}/api/mechanic/my-specialties`, {
      headers: { Authorization: `Bearer ${token}` }
    })
      .then(res => res.ok ? res.json() : [])
      .then((data: string[]) => {
        localStorage.setItem('userSpecialties', JSON.stringify(data));
        const isJefe = data.some(s => s.toLowerCase().includes('jefe'));
        setIsJefeTaller(isJefe);
      })
      .catch(() => {
        // Fallback: si falla el endpoint, intentar con el endpoint de revisiones
        // Si tiene acceso, es que es jefe. Si no, no es jefe.
        fetch(`${API}/api/jefetaller/revisiones-nuevas`, {
          headers: { Authorization: `Bearer ${token}` }
        })
          .then(res => { if (res.ok) setIsJefeTaller(true); })
          .catch(() => {});
      });
  }, [navigate]);

  const navItems = [
    { to: '/mecanico/dashboard', icon: <Wrench className="w-5 h-5" />, label: 'Dashboard' },
    ...(isJefeTaller ? [{ to: '/mecanico/revisiones', icon: <ClipboardList className="w-5 h-5" />, label: 'Revisiones Pendientes' }] : []),
    { to: '/mecanico/config', icon: <Settings className="w-5 h-5" />, label: 'Configuración' }
  ];

  const handleLogout = () => {
    localStorage.removeItem('token');
    localStorage.removeItem('userRole');
    localStorage.removeItem('userEmail');
    localStorage.removeItem('userSpecialties');
    navigate('/login');
  };

  return (
    <div className="min-h-screen bg-[#F8F9FA] flex font-sans text-gray-800">
      {/* Sidebar */}
      <aside className="w-64 bg-white border-r border-gray-100 flex-col hidden md:flex shrink-0 shadow-sm z-10">
        <div className="h-20 flex items-center px-8 border-b border-gray-50">
          <h1 className="text-2xl font-bold text-gray-800 tracking-tight flex items-center gap-2">
            <div className="p-2 bg-gradient-to-tr from-blue-600 to-indigo-600 rounded-lg text-white">
              <Car className="w-5 h-5" />
            </div>
            AutoTaller<span className="text-blue-600">Pro</span>
          </h1>
        </div>

        <nav className="flex-1 py-8 px-4 space-y-1">
          {navItems.map(({ to, icon, label }) => (
            <NavLink
              key={to}
              to={to}
              className={({ isActive }) =>
                `flex items-center gap-3 px-4 py-3 rounded-xl font-medium transition-all duration-200 ${
                  isActive
                    ? 'bg-blue-50 text-blue-700 font-semibold shadow-sm'
                    : 'text-gray-500 hover:bg-gray-50 hover:text-gray-900'
                }`
              }
            >
              {icon}
              {label}
            </NavLink>
          ))}
        </nav>

        <div className="p-4 border-t border-gray-50">
          <button
            onClick={handleLogout}
            className="flex items-center justify-center gap-2 w-full px-4 py-3 text-red-500 hover:bg-red-50 rounded-xl font-medium transition-colors"
          >
            <LogOut className="w-5 h-5" />
            Cerrar Sesión
          </button>
        </div>
      </aside>

      {/* Main content */}
      <main className="flex-1 flex flex-col h-screen overflow-hidden">
        {/* Top Header */}
        <header className="h-20 bg-white/80 backdrop-blur-md border-b border-gray-100 flex items-center justify-between px-8 shrink-0 shadow-sm z-10">
          <div>
            <h2 className="text-xl font-semibold text-gray-800">Portal Mecánico</h2>
            <p className="text-sm text-gray-500">Hola de nuevo, experto {displayName}</p>
          </div>

          <div className="flex items-center gap-4">
            <LanguageSwitcher />
            
            <NotificationDropdown />

            <div
              className="w-10 h-10 rounded-full bg-gradient-to-tr from-orange-400 to-red-500 flex items-center justify-center text-white font-bold shadow-md"
            >
              {displayName.charAt(0).toUpperCase()}
            </div>
          </div>
        </header>

        {/* Page content */}
        <div className="flex-1 overflow-auto bg-[#F8F9FA]">
          <Outlet />
        </div>
      </main>
    </div>
  );
}
