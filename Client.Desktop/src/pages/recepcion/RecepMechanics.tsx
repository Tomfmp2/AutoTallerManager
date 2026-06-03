import { useState, useEffect } from 'react';
import { Users, Search, Activity, Mail } from 'lucide-react';

interface MechanicDto {
  id: number;
  name: string;
  email: string;
  email: string;
  specialties: string[];
}

interface SpecialtyDto {
  id: number;
  name: string;
  description: string;
}

export default function RecepMechanics() {
  const [mechanics, setMechanics] = useState<MechanicDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [searchTerm, setSearchTerm] = useState('');
  
  const [isCreating, setIsCreating] = useState(false);
  const [specialtiesList, setSpecialtiesList] = useState<SpecialtyDto[]>([]);
  const [newUser, setNewUser] = useState({
    firstName: '',
    lastName: '',
    email: '',
    phone: '',
    password: '',
    roleName: 'Mecanico',
    specialtyIds: [] as number[]
  });
  const [alertInfo, setAlertInfo] = useState<{ type: 'error' | 'success' | null; message: string }>({ type: null, message: '' });

  const fetchMechanics = async () => {
    try {
      const token = localStorage.getItem('token');
      const res = await fetch('http://localhost:5219/api/recepcion/mecanicos', {
        headers: {
          'Authorization': `Bearer ${token}`
        }
      });
      if (res.ok) {
        const data = await res.json();
        setMechanics(data);
      }
    } catch (e) {
      console.error(e);
    } finally {
      setLoading(false);
    }
  };

  const fetchSpecialties = async () => {
    try {
      const token = localStorage.getItem('token');
      const res = await fetch('http://localhost:5219/api/specialties', {
        headers: { 'Authorization': `Bearer ${token}` }
      });
      if (res.ok) {
        setSpecialtiesList(await res.json());
      }
    } catch (e) {
      console.error(e);
    }
  };

  useEffect(() => {
    fetchMechanics();
    fetchSpecialties();
  }, []);

  useEffect(() => {
    if (alertInfo.type) {
      const timer = setTimeout(() => setAlertInfo({ type: null, message: '' }), 5000);
      return () => clearTimeout(timer);
    }
  }, [alertInfo]);

  const handleCreateUser = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const token = localStorage.getItem('token');
      const res = await fetch('http://localhost:5219/api/auth/register', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${token}`
        },
        body: JSON.stringify({
          workshopId: 1,
          roleName: newUser.roleName,
          firstName: newUser.firstName,
          lastName: newUser.lastName,
          email: newUser.email,
          phone: newUser.phone,
          password: newUser.password,
          specialtyIds: newUser.specialtyIds
        })
      });
      
      if (res.ok) {
        setIsCreating(false);
        setNewUser({ firstName: '', lastName: '', email: '', phone: '', password: '', roleName: 'Mecanico', specialtyIds: [] });
        fetchMechanics(); // recargar en caso de que haya creado un mecánico
        setAlertInfo({ type: 'success', message: 'Mecánico creado exitosamente.' });
      } else {
        try {
          const data = await res.json();
          setAlertInfo({ type: 'error', message: data.message || 'Error al crear usuario.' });
        } catch {
          setAlertInfo({ type: 'error', message: 'Error de servidor. Verifique los datos.' });
        }
      }
    } catch (err) {
      setAlertInfo({ type: 'error', message: 'Error de conexión. Intente de nuevo.' });
    }
  };

  const filteredMechanics = mechanics.filter(m => 
    m.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
    m.email.toLowerCase().includes(searchTerm.toLowerCase()) ||
    m.specialties.some(s => s.toLowerCase().includes(searchTerm.toLowerCase()))
  );

  return (
    <div className="p-8 animate-fade-in">
      <div className="mb-8 flex flex-col md:flex-row md:items-end justify-between gap-4">
        <div>
          <h1 className="text-3xl font-bold text-gray-800 tracking-tight flex items-center gap-3">
            <div className="p-2.5 bg-blue-100 text-blue-600 rounded-xl">
              <Users className="w-7 h-7" />
            </div>
            Directorio de Mecánicos
          </h1>
          <p className="text-gray-500 mt-2 text-lg">Consulta los mecánicos disponibles y sus especialidades</p>
        </div>
        <button
          onClick={() => setIsCreating(true)}
          className="flex items-center gap-2 px-6 py-3 bg-blue-600 hover:bg-blue-700 text-white font-bold rounded-xl shadow-md shadow-blue-500/20 transition-all"
        >
          <Users className="w-5 h-5" />
          Nuevo Mecánico
        </button>
      </div>

      {alertInfo.type && (
        <div className={`mb-6 p-4 rounded-xl border flex items-start gap-3 ${
          alertInfo.type === 'success' ? 'bg-emerald-50 border-emerald-100 text-emerald-800' : 'bg-red-50 border-red-100 text-red-800'
        }`}>
          {alertInfo.type === 'success' ? <Activity className="w-5 h-5 shrink-0" /> : <Activity className="w-5 h-5 shrink-0" />}
          <div>
            <h4 className="font-bold text-sm">{alertInfo.type === 'success' ? 'Éxito' : 'Error'}</h4>
            <p className="text-sm mt-0.5 opacity-90">{alertInfo.message}</p>
          </div>
        </div>
      )}

      {isCreating && (
        <div className="mb-8 bg-white rounded-2xl shadow-sm border border-blue-100 overflow-hidden animate-fade-in">
          <div className="px-6 py-4 border-b border-gray-50 bg-gradient-to-r from-blue-50 to-indigo-50">
            <h2 className="text-lg font-bold text-gray-800 flex items-center gap-2">
              <Users className="w-5 h-5 text-blue-600" />
              Registrar Nuevo Mecánico
            </h2>
          </div>
          <form onSubmit={handleCreateUser} className="p-6">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <div>
                <label className="block text-sm font-bold text-gray-700 mb-2">Nombres *</label>
                <input required type="text" value={newUser.firstName} onChange={e => setNewUser({...newUser, firstName: e.target.value})} className="w-full px-4 py-2 border border-gray-200 rounded-xl focus:ring-2 focus:ring-blue-500 bg-white" placeholder="Ej. Juan" />
              </div>
              <div>
                <label className="block text-sm font-bold text-gray-700 mb-2">Apellidos *</label>
                <input required type="text" value={newUser.lastName} onChange={e => setNewUser({...newUser, lastName: e.target.value})} className="w-full px-4 py-2 border border-gray-200 rounded-xl focus:ring-2 focus:ring-blue-500 bg-white" placeholder="Ej. Pérez" />
              </div>
              <div>
                <label className="block text-sm font-bold text-gray-700 mb-2">Email *</label>
                <input required type="email" value={newUser.email} onChange={e => setNewUser({...newUser, email: e.target.value})} className="w-full px-4 py-2 border border-gray-200 rounded-xl focus:ring-2 focus:ring-blue-500 bg-white" placeholder="correo@ejemplo.com" />
              </div>
              <div>
                <label className="block text-sm font-bold text-gray-700 mb-2">Teléfono</label>
                <input type="text" value={newUser.phone} onChange={e => setNewUser({...newUser, phone: e.target.value})} className="w-full px-4 py-2 border border-gray-200 rounded-xl focus:ring-2 focus:ring-blue-500 bg-white" placeholder="+57 300 0000000" />
              </div>
              <div className="md:col-span-2">
                <label className="block text-sm font-bold text-gray-700 mb-2">Contraseña provisional *</label>
                <input required type="password" value={newUser.password} onChange={e => setNewUser({...newUser, password: e.target.value})} className="w-full px-4 py-2 border border-gray-200 rounded-xl focus:ring-2 focus:ring-blue-500 bg-white" placeholder="••••••••" />
              </div>
              <div className="md:col-span-2">
                <label className="block text-sm font-bold text-gray-700 mb-2">Especialidades / Cargos del Mecánico</label>
                <div className="grid grid-cols-1 md:grid-cols-3 lg:grid-cols-4 gap-2 max-h-48 overflow-y-auto p-3 border border-gray-200 rounded-xl bg-gray-50">
                  {specialtiesList.map(sp => (
                    <label key={sp.id} className="flex items-start gap-2 cursor-pointer p-1">
                      <input 
                        type="checkbox" 
                        className="mt-1 text-blue-600 focus:ring-blue-500"
                        checked={newUser.specialtyIds.includes(sp.id)}
                        onChange={e => {
                          if (e.target.checked) {
                            setNewUser({...newUser, specialtyIds: [...newUser.specialtyIds, sp.id]});
                          } else {
                            setNewUser({...newUser, specialtyIds: newUser.specialtyIds.filter(id => id !== sp.id)});
                          }
                        }}
                      />
                      <div>
                        <p className="text-xs font-bold text-gray-800">{sp.name}</p>
                      </div>
                    </label>
                  ))}
                </div>
              </div>

              <div className="md:col-span-2 pt-4 flex gap-3">
                <button type="button" onClick={() => setIsCreating(false)} className="flex-1 px-4 py-2 bg-gray-100 text-gray-700 font-bold rounded-xl hover:bg-gray-200 transition-colors">
                  Cancelar
                </button>
                <button type="submit" className="flex-[2] px-4 py-2 bg-blue-600 text-white font-bold rounded-xl hover:bg-blue-700 shadow-md shadow-blue-500/20 transition-all">
                  Guardar Mecánico
                </button>
              </div>
            </div>
          </form>
        </div>
      )}

      <div className="bg-white rounded-2xl shadow-sm border border-gray-100 overflow-hidden">
        <div className="p-4 border-b border-gray-100 bg-gray-50/50">
          <div className="relative">
            <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-5 h-5 text-gray-400" />
            <input
              type="text"
              placeholder="Buscar por nombre, email o especialidad..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="w-full pl-10 pr-4 py-2 border border-gray-200 rounded-xl focus:ring-2 focus:ring-blue-500 bg-white"
            />
          </div>
        </div>

        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="bg-gray-50 border-b border-gray-100">
                <th className="p-4 text-sm font-semibold text-gray-600">Nombre</th>
                <th className="p-4 text-sm font-semibold text-gray-600">Email</th>
                <th className="p-4 text-sm font-semibold text-gray-600">Especialidades</th>
                <th className="p-4 text-sm font-semibold text-gray-600">Estado</th>
              </tr>
            </thead>
            <tbody>
              {loading ? (
                <tr>
                  <td colSpan={4} className="p-8 text-center text-gray-500">Cargando mecánicos...</td>
                </tr>
              ) : filteredMechanics.length === 0 ? (
                <tr>
                  <td colSpan={4} className="p-8 text-center text-gray-500">No se encontraron mecánicos</td>
                </tr>
              ) : (
                filteredMechanics.map(mechanic => (
                  <tr key={mechanic.id} className="border-b border-gray-50 hover:bg-gray-50/50 transition-colors">
                    <td className="p-4">
                      <div className="flex items-center gap-3">
                        <div className="w-10 h-10 rounded-full bg-gradient-to-tr from-blue-100 to-indigo-100 flex items-center justify-center text-blue-700 font-bold">
                          {mechanic.name.charAt(0)}
                        </div>
                        <span className="font-medium text-gray-800">{mechanic.name}</span>
                      </div>
                    </td>
                    <td className="p-4">
                      <div className="flex items-center gap-2 text-gray-500">
                        <Mail className="w-4 h-4" />
                        {mechanic.email || 'N/A'}
                      </div>
                    </td>
                    <td className="p-4">
                      <div className="flex flex-wrap gap-1">
                        {mechanic.specialties.length > 0 ? (
                          mechanic.specialties.map((spec, idx) => (
                            <span key={idx} className="px-2 py-1 bg-blue-50 text-blue-700 text-xs font-semibold rounded-lg">
                              {spec}
                            </span>
                          ))
                        ) : (
                          <span className="text-gray-400 text-sm">Sin especialidades</span>
                        )}
                      </div>
                    </td>
                    <td className="p-4">
                      <span className="inline-flex items-center gap-1.5 px-3 py-1 rounded-full text-sm font-medium bg-emerald-50 text-emerald-700">
                        <Activity className="w-4 h-4" /> Activo
                      </span>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
