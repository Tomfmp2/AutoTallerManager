import { useEffect } from 'react';
import { Navigate, Outlet, Route, Routes, useLocation } from 'react-router-dom';
import { Alert, Loading } from './components/Feedback';
import { AppLayout } from './components/AppLayout';
import { Page } from './components/Page';
import { billing, frontDesk, refreshSession, useSession, useSessionState, type Session } from './lib/session';
import { useAction } from './lib/useAction';
import { Button } from './components/Button';
import { Account } from './pages/Account';
import { AdminHome } from './pages/AdminHome';
import { Changes } from './pages/Changes';
import { Customers } from './pages/Customers';
import { ClientHistory } from './pages/ClientHistory';
import { ClientHome } from './pages/ClientHome';
import { ClientVehicles } from './pages/ClientVehicles';
import { Invoices } from './pages/Invoices';
import { Login } from './pages/Login';
import { Mechanics } from './pages/Mechanics';
import { OrderPage } from './pages/OrderPage';
import { Orders } from './pages/Orders';
import { Parts } from './pages/Parts';
import { ReceptionHome } from './pages/ReceptionHome';
import { Register } from './pages/Register';
import { Reviews } from './pages/Reviews';
import { Users } from './pages/Users';
import { Vehicles } from './pages/Vehicles';
import { Work } from './pages/Work';

export default function App() {
  return (
    <Routes>
      <Route path="/entrar" element={<Login />} />
      <Route path="/registro" element={<Register />} />
      <Route element={<RequireSession />}>
        <Route element={<AppLayout />}>
          <Route index element={<Home />} />
          <Route path="cuenta" element={<Account />} />
          <Route element={<Only when={({ rol }) => frontDesk.includes(rol)} />}>
            <Route path="ordenes" element={<Orders />} />
            <Route path="ordenes/:id" element={<OrderPage />} />
            <Route path="clientes" element={<Customers />} />
            <Route path="vehiculos" element={<Vehicles />} />
            <Route path="repuestos" element={<Parts />} />
            <Route path="mecanicos" element={<Mechanics />} />
          </Route>
          <Route element={<Only when={({ rol }) => billing.includes(rol)} />}>
            <Route path="facturas" element={<Invoices />} />
          </Route>
          <Route element={<Only when={({ rol }) => rol === 'Mecanico'} />}>
            <Route path="trabajo" element={<Work />} />
            <Route path="trabajo/:id" element={<Work />} />
          </Route>
          <Route element={<Only when={({ esJefeTaller }) => esJefeTaller} />}>
            <Route path="revisiones" element={<Reviews />} />
            <Route path="revisiones/:id" element={<Reviews />} />
          </Route>
          <Route element={<Only when={({ rol }) => rol === 'Cliente'} />}>
            <Route path="mis-vehiculos" element={<ClientVehicles />} />
            <Route path="historial" element={<ClientHistory />} />
          </Route>
          <Route element={<Only when={({ rol }) => rol === 'Admin'} />}>
            <Route path="usuarios" element={<Users />} />
            <Route path="cambios" element={<Changes />} />
          </Route>
          <Route path="*" element={<NotFound />} />
        </Route>
      </Route>
    </Routes>
  );
}

function RequireSession() {
  const { status } = useSessionState();
  const location = useLocation();
  if (status === 'restoring') return <Restoring />;
  if (status === 'out') return <Navigate to="/entrar" replace state={{ from: location.pathname }} />;
  return <Outlet />;
}

/** Al recargar la página se recupera la sesión con la cookie. */
function Restoring() {
  const { run, error } = useAction();
  const restore = () => run(refreshSession);
  useEffect(() => {
    void restore();
    // Solo al abrir la página; después reintenta la persona con el botón.
  }, []);

  return (
    <main className="mx-auto max-w-md space-y-4 px-4 py-24">
      {error ? (
        <>
          <Alert>No hay conexión con el servidor. Revisa que esté encendido.</Alert>
          <Button onClick={restore}>Reintentar</Button>
        </>
      ) : (
        <Loading />
      )}
    </main>
  );
}

function Only({ when }: { when: (session: Session) => boolean }) {
  return when(useSession()) ? <Outlet /> : <Navigate to="/" replace />;
}

function Home() {
  const { rol, esJefeTaller } = useSession();
  switch (rol) {
    case 'Admin':
      return <AdminHome />;
    case 'Recepcionista':
      return <ReceptionHome />;
    case 'Mecanico':
      return <Navigate to={esJefeTaller ? '/revisiones' : '/trabajo'} replace />;
    case 'Contador':
      return <Navigate to="/facturas" replace />;
    case 'Cliente':
      return <ClientHome />;
  }
}

function NotFound() {
  return (
    <Page title="Esta página no existe">
      <p>Usa el menú para volver a una sección del taller.</p>
    </Page>
  );
}
