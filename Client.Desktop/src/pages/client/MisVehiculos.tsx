import { useEffect, useState } from 'react';
import { Car, AlertCircle, CheckCircle } from '../../components/icons';

interface ClientVehicle {
  id: number; brand: string; model: string; year: number;
  color: string; licensePlate: string; mileage: number;
  activeStatus: string | null; activeOrderId: number | null;
}

const statusConfig: Record<string, { label: string; color: string }> = {
  'Pendiente':           { label: 'Pendiente',          color: 'bg-amber-100 text-amber-700' },
  'En Reparación':       { label: 'En Reparación',       color: 'bg-blue-100 text-blue-700' },
  'En Pruebas':          { label: 'En Pruebas',          color: 'bg-purple-100 text-purple-700' },
  'Listo para Entregar': { label: 'Listo para Entregar', color: 'bg-green-100 text-green-700' },
};

const API = 'http://localhost:5219/api/dashboard/client';

function VehicleCard({ v }: { v: ClientVehicle }) {
  const status = v.activeStatus ? statusConfig[v.activeStatus] : null;
  return (
    <div className="bg-white rounded-3xl p-6 shadow-sm border border-gray-100 hover:shadow-md transition-all group relative overflow-hidden">
      <div className="absolute -top-8 -right-8 w-32 h-32 bg-blue-50 rounded-full opacity-0 group-hover:opacity-60 transition-opacity duration-500" />
      {status ? (
        <div className={`inline-flex items-center gap-1.5 px-3 py-1 rounded-full text-xs font-semibold mb-4 ${status.color}`}>
          {status.label}
        </div>
      ) : (
        <div className="inline-flex items-center gap-1.5 px-3 py-1 rounded-full text-xs font-semibold mb-4 bg-gray-100 text-gray-500">
          <CheckCircle className="w-3.5 h-3.5" /> Sin servicio activo
        </div>
      )}
      <div className="w-14 h-14 bg-gradient-to-br from-blue-500 to-indigo-600 rounded-2xl flex items-center justify-center mb-4 shadow-md">
        <Car className="w-7 h-7 text-white" />
      </div>
      <h3 className="text-lg font-extrabold text-gray-800">{v.brand} {v.model}</h3>
      <p className="text-gray-400 text-sm font-medium">{v.year}</p>
      <div className="mt-5 pt-5 border-t border-gray-50 grid grid-cols-2 gap-3">
        <div><p className="text-xs text-gray-400 uppercase tracking-wide font-semibold">Placa</p>
          <p className="text-sm font-bold text-gray-700 mt-0.5">{v.licensePlate}</p></div>
        <div><p className="text-xs text-gray-400 uppercase tracking-wide font-semibold">Color</p>
          <p className="text-sm font-bold text-gray-700 mt-0.5">{v.color}</p></div>
        <div className="col-span-2"><p className="text-xs text-gray-400 uppercase tracking-wide font-semibold">Kilometraje</p>
          <p className="text-sm font-bold text-gray-700 mt-0.5">{v.mileage.toLocaleString()} km</p></div>
      </div>
    </div>
  );
}

export default function MisVehiculos() {
  const [vehicles, setVehicles] = useState<ClientVehicle[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const token = localStorage.getItem('token');
    const headers = { 'Authorization': `Bearer ${token}` };
    fetch(`${API}/vehiculos`, { headers })
      .then(r => r.ok ? r.json() : [])
      .then(v => setVehicles(v))
      .catch(() => setError('Error cargando datos.'))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return (
    <div className="flex items-center justify-center min-h-[50vh]">
      <div className="animate-spin w-10 h-10 border-4 border-blue-600 border-t-transparent rounded-full" />
    </div>
  );

  if (error) return (
    <div className="flex flex-col items-center justify-center min-h-[50vh] text-center gap-4">
      <AlertCircle className="w-12 h-12 text-red-400" />
      <p className="text-gray-500">{error}</p>
    </div>
  );

  return (
    <div className="max-w-6xl mx-auto space-y-8 pb-10">
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-2xl font-bold text-gray-800">Mis Vehículos</h2>
          <p className="text-sm text-gray-500 mt-1">
            {vehicles.length === 0 ? 'No tienes vehículos registrados'
              : `${vehicles.length} vehículo${vehicles.length > 1 ? 's' : ''} registrado${vehicles.length > 1 ? 's' : ''}`}
          </p>
        </div>
      </div>

      {vehicles.length === 0 ? (
        <div className="bg-white rounded-3xl p-16 shadow-sm border border-gray-100 flex flex-col items-center text-center">
          <div className="w-20 h-20 bg-gray-50 rounded-full flex items-center justify-center mb-6">
            <Car className="w-10 h-10 text-gray-300" />
          </div>
          <h3 className="text-xl font-bold text-gray-700 mb-2">Sin vehículos registrados</h3>
          <p className="text-gray-400 text-sm max-w-xs mb-6">Actualmente no tienes vehículos asignados en el taller.</p>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {vehicles.map(v => <VehicleCard key={v.id} v={v} />)}
        </div>
      )}
    </div>
  );
}
