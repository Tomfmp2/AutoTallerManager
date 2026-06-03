import React, { useState, useEffect } from 'react';
import { Search, Trash2, Car, Calendar, Hash, Info, User, Activity, PenTool, Plus, X } from '../../components/icons';

interface VehiculoDto {
  id: number;
  placa: string;
  vin: string;
  anio: number;
  kilometraje: number;
  marca: string;
  modelo: string;
  color: string;
  propietarioActual: string | null;
  totalOrdenesServicio: number;
  createdAt: string;
}

export default function AdminVehicles() {
  const [vehicles, setVehicles] = useState<VehiculoDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [searchTerm, setSearchTerm] = useState('');

  // Estados para el Modal
  const [showAddModal, setShowAddModal] = useState(false);
  const [saving, setSaving] = useState(false);
  
  // Catálogos
  const [clientes, setClientes] = useState<any[]>([]);
  const [brands, setBrands] = useState<any[]>([]);
  const [models, setModels] = useState<any[]>([]);
  const [colors, setColors] = useState<any[]>([]);

  // Formulario
  const [formData, setFormData] = useState({
    customerId: '',
    brandId: '',
    modelId: '',
    colorId: '',
    placa: '',
    vin: '',
    anio: new Date().getFullYear(),
    kilometraje: 0,
    notas: ''
  });

  const fetchVehicles = async () => {
    setLoading(true);
    try {
      const token = localStorage.getItem('token');
      const res = await fetch(`http://localhost:5219/api/vehiculos`, {
        headers: { 'Authorization': `Bearer ${token}` }
      });
      if (res.ok) {
        let data = await res.json();
        if (data.items) data = data.items;
        
        if (searchTerm) {
          const term = searchTerm.toLowerCase();
          data = data.filter((v: VehiculoDto) => 
            v.placa?.toLowerCase().includes(term) ||
            v.vin?.toLowerCase().includes(term) ||
            v.marca?.toLowerCase().includes(term) ||
            v.modelo?.toLowerCase().includes(term) ||
            v.propietarioActual?.toLowerCase().includes(term)
          );
        }
        setVehicles(data);
      }
    } catch (e) {
      console.error(e);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchVehicles();
  }, []);

  // Cargar catálogos cuando se abre el modal
  useEffect(() => {
    if (showAddModal && clientes.length === 0) {
      const token = localStorage.getItem('token');
      const headers = { 'Authorization': `Bearer ${token}` };

      fetch('http://localhost:5219/api/clientes', { headers })
        .then(r => r.json()).then(d => setClientes(d.items || d)).catch(console.error);

      fetch('http://localhost:5219/api/catalogs/vehicle-brands', { headers })
        .then(r => r.json()).then(setBrands).catch(console.error);

      fetch('http://localhost:5219/api/catalogs/vehicle-colors', { headers })
        .then(r => r.json()).then(setColors).catch(console.error);
    }
  }, [showAddModal]);

  // Cargar modelos cuando cambia la marca
  useEffect(() => {
    if (formData.brandId) {
      const token = localStorage.getItem('token');
      fetch(`http://localhost:5219/api/catalogs/vehicle-models?brandId=${formData.brandId}`, {
        headers: { 'Authorization': `Bearer ${token}` }
      }).then(r => r.json()).then(setModels).catch(console.error);
      
      setFormData(prev => ({ ...prev, modelId: '' }));
    } else {
      setModels([]);
      setFormData(prev => ({ ...prev, modelId: '' }));
    }
  }, [formData.brandId]);

  const handleDelete = async (id: number, placa: string) => {
    if (!window.confirm(`¿Estás seguro que deseas ELIMINAR el vehículo con placa ${placa}? Esta acción lo ocultará del sistema.`)) return;
    
    try {
      const token = localStorage.getItem('token');
      const res = await fetch(`http://localhost:5219/api/vehiculos/${id}`, {
        method: 'DELETE',
        headers: { 'Authorization': `Bearer ${token}` }
      });
      
      if (res.ok) {
        setVehicles(prev => prev.filter(v => v.id !== id));
      } else {
        alert('Error al eliminar el vehículo.');
      }
    } catch (error) {
      console.error(error);
    }
  };

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setSaving(true);
    try {
      const token = localStorage.getItem('token');
      const res = await fetch('http://localhost:5219/api/vehiculos', {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
          customerId: Number(formData.customerId),
          modelId: Number(formData.modelId),
          colorId: Number(formData.colorId),
          placa: formData.placa,
          vin: formData.vin,
          anio: Number(formData.anio),
          kilometraje: Number(formData.kilometraje),
          notas: formData.notas
        })
      });

      if (res.ok) {
        setShowAddModal(false);
        setFormData({ customerId: '', brandId: '', modelId: '', colorId: '', placa: '', vin: '', anio: new Date().getFullYear(), kilometraje: 0, notas: '' });
        fetchVehicles();
      } else {
        const err = await res.json();
        alert('Error al crear: ' + (err.message || 'Verifica los datos'));
      }
    } catch (err) {
      console.error(err);
      alert('Error de conexión');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 bg-white p-6 rounded-2xl shadow-sm border border-gray-100">
        <div>
          <h2 className="text-3xl font-black tracking-tight text-gray-900">Directorio Automotor</h2>
          <p className="text-sm text-gray-500 font-medium mt-1">Supervisa todos los vehículos registrados, su historial y dueños.</p>
        </div>
        
        <div className="flex flex-col md:flex-row items-center gap-3 w-full md:w-auto">
          <div className="relative w-full md:w-[320px]">
            <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
              <Search className="h-5 w-5 text-gray-400" />
            </div>
            <input
              type="text"
              placeholder="Placa, VIN, Marca..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              onKeyDown={(e) => e.key === 'Enter' && fetchVehicles()}
              className="block w-full pl-10 pr-4 py-2.5 border border-gray-200 rounded-xl leading-5 bg-gray-50 placeholder-gray-400 focus:outline-none focus:bg-white focus:ring-2 focus:ring-emerald-500 focus:border-emerald-500 transition-all sm:text-sm"
            />
          </div>
          <button 
            onClick={fetchVehicles}
            className="px-4 py-2.5 bg-gray-100 text-gray-700 text-sm font-bold rounded-xl hover:bg-gray-200 transition-colors w-full md:w-auto"
          >
            Buscar
          </button>
          <button 
            onClick={() => setShowAddModal(true)}
            className="px-4 py-2.5 bg-emerald-600 text-white text-sm font-bold rounded-xl hover:bg-emerald-700 transition-colors w-full md:w-auto flex items-center justify-center gap-2"
          >
            <Plus className="w-4 h-4" /> Agregar Vehículo
          </button>
        </div>
      </div>

      <div className="bg-white rounded-2xl shadow-sm border border-gray-100 overflow-hidden">
        <div className="overflow-x-auto">
          <table className="w-full text-left text-sm text-gray-600">
            <thead className="bg-gray-50/80 text-gray-500 text-xs uppercase font-extrabold tracking-wider border-b border-gray-100">
              <tr>
                <th className="px-6 py-5">Identificación del Vehículo</th>
                <th className="px-6 py-5">Propietario / Cliente</th>
                <th className="px-6 py-5">Especificaciones</th>
                <th className="px-6 py-5 text-center">Órdenes</th>
                <th className="px-6 py-5 text-right">Acciones</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {loading ? (
                <tr>
                  <td colSpan={5} className="p-12 text-center">
                    <div className="inline-block animate-spin rounded-full h-8 w-8 border-b-2 border-emerald-600"></div>
                    <p className="mt-2 text-gray-500 font-medium">Cargando vehículos...</p>
                  </td>
                </tr>
              ) : vehicles.length === 0 ? (
                <tr>
                  <td colSpan={5} className="p-12 text-center text-gray-500">
                    <Car className="w-12 h-12 mx-auto text-gray-300 mb-3" />
                    <p className="font-semibold text-lg text-gray-600">No se encontraron vehículos.</p>
                    <p className="text-sm">Intenta con otros términos de búsqueda.</p>
                  </td>
                </tr>
              ) : (
                vehicles.map(v => (
                  <tr key={v.id} className="hover:bg-emerald-50/30 transition-colors group">
                    <td className="px-6 py-4">
                      <div className="flex items-center gap-4">
                        <div className="w-12 h-12 rounded-xl bg-gradient-to-br from-emerald-100 to-teal-100 flex items-center justify-center text-emerald-700 shadow-sm border border-emerald-200/50">
                          <Car className="w-6 h-6" />
                        </div>
                        <div>
                          <div className="flex items-center gap-2">
                            <p className="font-black text-gray-900 text-lg uppercase tracking-wider">{v.placa}</p>
                            <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-gray-100 text-gray-500 border border-gray-200">
                              ID: {v.id}
                            </span>
                          </div>
                          <p className="text-xs font-mono text-gray-500 bg-gray-50 px-1.5 py-0.5 rounded inline-block mt-1">VIN: {v.vin}</p>
                        </div>
                      </div>
                    </td>
                    <td className="px-6 py-4">
                      <div className="flex items-center gap-2">
                        <div className="w-8 h-8 rounded-full bg-indigo-50 flex items-center justify-center text-indigo-600">
                          <User className="w-4 h-4" />
                        </div>
                        <div>
                          <p className="font-bold text-gray-800">{v.propietarioActual || 'Sin Asignar'}</p>
                          <p className="text-xs text-gray-400">Dueño Registrado</p>
                        </div>
                      </div>
                    </td>
                    <td className="px-6 py-4">
                      <p className="font-bold text-gray-800">{v.marca} {v.modelo}</p>
                      <p className="text-xs text-gray-500 flex items-center gap-1.5 mt-0.5">
                        <Calendar className="w-3.5 h-3.5" /> {v.anio} &bull; 
                        <Activity className="w-3.5 h-3.5 ml-1" /> {v.kilometraje.toLocaleString()} km
                      </p>
                    </td>
                    <td className="px-6 py-4 text-center">
                      <span className={`inline-flex items-center justify-center w-8 h-8 rounded-full font-bold text-sm
                        ${v.totalOrdenesServicio > 0 ? 'bg-emerald-100 text-emerald-700' : 'bg-gray-100 text-gray-500'}`}>
                        {v.totalOrdenesServicio}
                      </span>
                    </td>
                    <td className="px-6 py-4 text-right">
                      <div className="flex items-center justify-end gap-2 opacity-0 group-hover:opacity-100 transition-opacity">
                        <button 
                          className="p-2 text-indigo-600 hover:bg-indigo-50 rounded-lg transition-colors tooltip"
                          title="Ver Detalles (Próximamente)"
                        >
                          <Info className="w-5 h-5" />
                        </button>
                        <button 
                          onClick={() => handleDelete(v.id, v.placa)}
                          className="p-2 text-red-500 hover:bg-red-50 hover:text-red-600 rounded-lg transition-colors tooltip"
                          title="Dar de Baja"
                        >
                          <Trash2 className="w-5 h-5" />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>

      {/* MODAL CREAR VEHICULO */}
      {showAddModal && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-gray-900/50 backdrop-blur-sm p-4">
          <div className="bg-white rounded-3xl shadow-2xl w-full max-w-2xl overflow-hidden flex flex-col max-h-[90vh]">
            <div className="px-6 py-5 border-b border-gray-100 flex justify-between items-center bg-gray-50/50">
              <h3 className="text-xl font-black text-gray-800 flex items-center gap-2">
                <Car className="w-6 h-6 text-emerald-600" /> Registrar Nuevo Vehículo
              </h3>
              <button onClick={() => setShowAddModal(false)} className="p-2 hover:bg-gray-200 rounded-full transition-colors">
                <X className="w-5 h-5 text-gray-500" />
              </button>
            </div>
            
            <form onSubmit={handleCreate} className="p-6 overflow-y-auto space-y-6">
              <div className="space-y-4">
                <h4 className="text-sm font-bold text-gray-500 uppercase tracking-wider">Asignación</h4>
                
                <div>
                  <label className="block text-sm font-bold text-gray-700 mb-1">Cliente Propietario *</label>
                  <select 
                    required
                    value={formData.customerId}
                    onChange={e => setFormData({...formData, customerId: e.target.value})}
                    className="w-full px-4 py-2.5 bg-gray-50 border border-gray-200 rounded-xl focus:ring-2 focus:ring-emerald-500 focus:border-emerald-500 transition-all font-medium text-gray-700"
                  >
                    <option value="">-- Seleccionar Cliente --</option>
                    {clientes.map(c => (
                      <option key={c.id} value={c.id}>
                        {c.nombre} (ID: {c.id})
                      </option>
                    ))}
                  </select>
                </div>

                <h4 className="text-sm font-bold text-gray-500 uppercase tracking-wider pt-2 border-t border-gray-100">Especificaciones</h4>

                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                  <div>
                    <label className="block text-sm font-bold text-gray-700 mb-1">Marca *</label>
                    <select 
                      required
                      value={formData.brandId}
                      onChange={e => setFormData({...formData, brandId: e.target.value})}
                      className="w-full px-4 py-2.5 bg-gray-50 border border-gray-200 rounded-xl focus:ring-2 focus:ring-emerald-500 transition-all font-medium text-gray-700"
                    >
                      <option value="">-- Marca --</option>
                      {brands.map(b => (
                        <option key={b.id} value={b.id}>{b.brandName}</option>
                      ))}
                    </select>
                  </div>
                  <div>
                    <label className="block text-sm font-bold text-gray-700 mb-1">Modelo *</label>
                    <select 
                      required
                      disabled={!formData.brandId}
                      value={formData.modelId}
                      onChange={e => setFormData({...formData, modelId: e.target.value})}
                      className="w-full px-4 py-2.5 bg-gray-50 border border-gray-200 rounded-xl focus:ring-2 focus:ring-emerald-500 transition-all font-medium text-gray-700 disabled:opacity-50"
                    >
                      <option value="">-- Modelo --</option>
                      {models.map(m => (
                        <option key={m.id} value={m.id}>{m.modelName}</option>
                      ))}
                    </select>
                  </div>
                  <div>
                    <label className="block text-sm font-bold text-gray-700 mb-1">Color *</label>
                    <select 
                      required
                      value={formData.colorId}
                      onChange={e => setFormData({...formData, colorId: e.target.value})}
                      className="w-full px-4 py-2.5 bg-gray-50 border border-gray-200 rounded-xl focus:ring-2 focus:ring-emerald-500 transition-all font-medium text-gray-700"
                    >
                      <option value="">-- Color --</option>
                      {colors.map(c => (
                        <option key={c.id} value={c.id}>{c.colorName}</option>
                      ))}
                    </select>
                  </div>
                </div>

                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  <div>
                    <label className="block text-sm font-bold text-gray-700 mb-1">Placa *</label>
                    <input 
                      type="text" required
                      value={formData.placa}
                      onChange={e => setFormData({...formData, placa: e.target.value.toUpperCase()})}
                      placeholder="Ej. ABC1234"
                      className="w-full px-4 py-2.5 bg-gray-50 border border-gray-200 rounded-xl focus:ring-2 focus:ring-emerald-500 uppercase font-medium text-gray-700"
                    />
                  </div>
                  <div>
                    <label className="block text-sm font-bold text-gray-700 mb-1">VIN *</label>
                    <input 
                      type="text" required minLength={17} maxLength={17}
                      value={formData.vin}
                      onChange={e => setFormData({...formData, vin: e.target.value.toUpperCase()})}
                      placeholder="17 caracteres"
                      className="w-full px-4 py-2.5 bg-gray-50 border border-gray-200 rounded-xl focus:ring-2 focus:ring-emerald-500 font-mono text-sm uppercase text-gray-700"
                    />
                  </div>
                </div>

                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  <div>
                    <label className="block text-sm font-bold text-gray-700 mb-1">Año de Fabricación *</label>
                    <input 
                      type="number" required min="1900" max={new Date().getFullYear() + 1}
                      value={formData.anio}
                      onChange={e => setFormData({...formData, anio: parseInt(e.target.value)})}
                      className="w-full px-4 py-2.5 bg-gray-50 border border-gray-200 rounded-xl focus:ring-2 focus:ring-emerald-500 font-medium text-gray-700"
                    />
                  </div>
                  <div>
                    <label className="block text-sm font-bold text-gray-700 mb-1">Kilometraje Inicial *</label>
                    <div className="relative">
                      <input 
                        type="number" required min="0"
                        value={formData.kilometraje}
                        onChange={e => setFormData({...formData, kilometraje: parseInt(e.target.value)})}
                        className="w-full pl-4 pr-12 py-2.5 bg-gray-50 border border-gray-200 rounded-xl focus:ring-2 focus:ring-emerald-500 font-medium text-gray-700"
                      />
                      <span className="absolute inset-y-0 right-4 flex items-center text-gray-400 font-bold text-sm pointer-events-none">km</span>
                    </div>
                  </div>
                </div>

                <div>
                  <label className="block text-sm font-bold text-gray-700 mb-1">Notas Adicionales</label>
                  <textarea 
                    value={formData.notas}
                    onChange={e => setFormData({...formData, notas: e.target.value})}
                    placeholder="Rayones, estado general al ingresar, accesorios extra..."
                    className="w-full px-4 py-2.5 bg-gray-50 border border-gray-200 rounded-xl focus:ring-2 focus:ring-emerald-500 transition-all font-medium text-gray-700 h-24 resize-none"
                  ></textarea>
                </div>
              </div>

              <div className="pt-4 border-t border-gray-100 flex justify-end gap-3">
                <button 
                  type="button"
                  onClick={() => setShowAddModal(false)}
                  className="px-6 py-2.5 font-bold text-gray-600 bg-gray-100 hover:bg-gray-200 rounded-xl transition-colors"
                >
                  Cancelar
                </button>
                <button 
                  type="submit"
                  disabled={saving}
                  className="px-6 py-2.5 font-bold text-white bg-emerald-600 hover:bg-emerald-700 disabled:opacity-50 rounded-xl transition-colors shadow-sm"
                >
                  {saving ? 'Guardando...' : 'Crear y Asignar Vehículo'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
