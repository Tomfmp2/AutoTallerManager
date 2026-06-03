import { useEffect, useState } from 'react';
import { CheckCircle, XCircle, AlertCircle, Calendar, Car, Clock, User, Package, Plus, Trash2 } from '../../components/icons';

const API = 'http://localhost:5219';

interface PendingOrder {
  id: number;
  numeroOrden?: string;
  serviceType?: string;
  tipoServicio?: string;
  vehicle?: string;
  licensePlate?: string;
  vehiclePlaca?: string;
  entryDate?: string;
  fechaIngreso?: string;
  scheduledDate?: string | null;
  workPerformed?: string | null;
  descripcion?: string | null;
  status?: string;
  clientName?: string;
  clienteNombre?: string;
}

interface Mechanic {
  id: number;
  name: string;
  specialties: string[];
}

interface PartDto {
  id: number;
  codigo: string;
  descripcion: string;
  precioUnitario: number;
  stockActual: number;
}

interface OrderPartSelection {
  partId: number;
  quantity: number;
  partName: string;
  unitPrice: number;
}

export default function JefeTallerRevisiones() {
  const [orders, setOrders] = useState<PendingOrder[]>([]);
  const [mechanics, setMechanics] = useState<Mechanic[]>([]);
  const [partsDb, setPartsDb] = useState<PartDto[]>([]);
  
  const [loading, setLoading] = useState(true);
  const [msg, setMsg] = useState<{ type: 'ok' | 'err'; text: string } | null>(null);
  
  const [expandedOrders, setExpandedOrders] = useState<Record<number, boolean>>({});
  const [submitting, setSubmitting] = useState<Record<number, boolean>>({});

  // Formularios de aprobación por orden
  const [selectedMechanics, setSelectedMechanics] = useState<Record<number, string>>({});
  const [estimatedHours, setEstimatedHours] = useState<Record<number, string>>({});
  const [selectedParts, setSelectedParts] = useState<Record<number, OrderPartSelection[]>>({});
  const [diagnosticNotes, setDiagnosticNotes] = useState<Record<number, string>>({});
  
  // Para rechazo
  const [rejectReasons, setRejectReasons] = useState<Record<number, string>>({});;

  const token = localStorage.getItem('token');
  const headers = { 'Content-Type': 'application/json', Authorization: `Bearer ${token}` };

  const showMsg = (type: 'ok' | 'err', text: string) => {
    setMsg({ type, text });
    setTimeout(() => setMsg(null), 4500);
  };

  const fetchData = async () => {
    setLoading(true);
    try {
      const [ordRes, mechRes, partRes] = await Promise.all([
        fetch(`${API}/api/jefetaller/revisiones-nuevas`, { headers }),
        fetch(`${API}/api/jefetaller/mecanicos`, { headers }),
        fetch(`${API}/api/repuestos?pageSize=1000`, { headers })
      ]);

      if (ordRes.ok) {
        const ordData = await ordRes.json();
        // Manejar tanto array directo como objeto Result wrapper
        if (Array.isArray(ordData)) setOrders(ordData);
        else if (ordData?.value && Array.isArray(ordData.value)) setOrders(ordData.value);
        else if (ordData?.Value && Array.isArray(ordData.Value)) setOrders(ordData.Value);
        else setOrders([]);
      }
      if (mechRes.ok) {
        const mechData = await mechRes.json();
        setMechanics(Array.isArray(mechData) ? mechData : mechData?.value || mechData?.Value || []);
      }
      if (partRes.ok) {
        const partsData = await partRes.json();
        setPartsDb(partsData.items || partsData || []);
      }
    } catch {
      showMsg('err', 'Error de conexión.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { fetchData(); }, []);

  const toggleOrder = (id: number) => setExpandedOrders(prev => ({ ...prev, [id]: !prev[id] }));
  const setSubmit = (id: number, val: boolean) => setSubmitting(prev => ({ ...prev, [id]: val }));

  const handleAddPart = (orderId: number, partId: string) => {
    if (!partId) return;
    const pId = Number(partId);
    const part = partsDb.find(p => p.id === pId);
    if (!part) return;

    const currentParts = selectedParts[orderId] || [];
    if (currentParts.some(p => p.partId === pId)) return; // Ya agregado

    const newSelection = { partId: pId, quantity: 1, partName: part.descripcion, unitPrice: part.precioUnitario };
    setSelectedParts({ ...selectedParts, [orderId]: [...currentParts, newSelection] });
  };

  const handleRemovePart = (orderId: number, partId: number) => {
    const currentParts = selectedParts[orderId] || [];
    setSelectedParts({ ...selectedParts, [orderId]: currentParts.filter(p => p.partId !== partId) });
  };

  const handlePartQtyChange = (orderId: number, partId: number, qty: number) => {
    if (qty < 1) return;
    const currentParts = selectedParts[orderId] || [];
    setSelectedParts({
      ...selectedParts,
      [orderId]: currentParts.map(p => p.partId === partId ? { ...p, quantity: qty } : p)
    });
  };

  const handleApprove = async (orderId: number) => {
    const mechanicId = selectedMechanics[orderId];
    const hours = estimatedHours[orderId];
    const parts = selectedParts[orderId] || [];
    const notes = diagnosticNotes[orderId] || '';

    if (!mechanicId) { showMsg('err', 'Selecciona un mecánico asignado.'); return; }
    if (!hours || Number(hours) <= 0) { showMsg('err', 'Ingresa las horas estimadas.'); return; }
    if (!notes.trim()) { showMsg('err', 'Escribe el diagnóstico: qué se revisó y qué se necesita.'); return; }

    setSubmit(orderId, true);
    try {
      const payload = {
        serviceOrderId: orderId,
        assignedMechanicId: Number(mechanicId),
        estimatedDurationHours: Number(hours),
        diagnosticNotes: notes,
        requiredParts: parts.map(p => ({ partId: p.partId, quantity: p.quantity }))
      };

      const res = await fetch(`${API}/api/jefetaller/revisiones/${orderId}/aprobar`, {
        method: 'POST', headers,
        body: JSON.stringify(payload)
      });

      if (res.ok) {
        showMsg('ok', ' Revisión aprobada y cotizada correctamente.');
        fetchData();
      } else {
        const e = await res.json();
        showMsg('err', e.message || 'Error al aprobar.');
      }
    } catch {
      showMsg('err', 'Error de conexión.');
    } finally {
      setSubmit(orderId, false);
    }
  };

  const handleReject = async (orderId: number) => {
    const reason = rejectReasons[orderId];
    if (!reason) { showMsg('err', 'Ingresa un motivo de rechazo.'); return; }
    setSubmit(orderId, true);
    try {
      const res = await fetch(`${API}/api/jefetaller/revisiones/${orderId}/rechazar`, {
        method: 'POST', headers,
        body: JSON.stringify({ serviceOrderId: orderId, reason })
      });
      if (res.ok) { showMsg('ok', ' Revisión rechazada.'); fetchData(); }
      else { const e = await res.json(); showMsg('err', e.message || 'Error al rechazar.'); }
    } catch { showMsg('err', 'Error de conexión.'); }
    finally { setSubmit(orderId, false); }
  };

  if (loading) return <div className="p-8 text-center text-gray-500 font-medium">Cargando revisiones...</div>;

  return (
    <div className="p-8 space-y-6 max-w-5xl mx-auto animate-fade-in relative">
      {/* Toast Alert */}
      <div className={`fixed top-6 left-1/2 -translate-x-1/2 z-50 transition-all duration-300 flex items-center gap-2 px-5 py-3 rounded-2xl shadow-xl border ${msg?.type === 'err' ? 'bg-red-50 text-red-700 border-red-100' : 'bg-green-50 text-green-700 border-green-100'} ${msg ? 'opacity-100 translate-y-0' : 'opacity-0 -translate-y-10 pointer-events-none'}`}>
        {msg?.type === 'err' ? <AlertCircle className="w-5 h-5" /> : <CheckCircle className="w-5 h-5" />}
        <span className="font-semibold text-sm">{msg?.text}</span>
      </div>

      <div className="flex items-center gap-3 mb-8">
        <div className="p-3 bg-blue-600 rounded-2xl text-white shadow-lg shadow-blue-500/30">
          <Clock className="w-6 h-6" />
        </div>
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Revisiones Pendientes</h1>
          <p className="text-sm text-gray-500">Asigna mecánicos, estima tiempo y repuestos para iniciar el servicio.</p>
        </div>
      </div>

      {orders.length === 0 ? (
        <div className="bg-white rounded-3xl p-12 text-center shadow-sm border border-gray-100">
          <Car className="w-16 h-16 mx-auto text-gray-200 mb-4" />
          <p className="text-xl font-bold text-gray-800">No hay revisiones pendientes</p>
          <p className="text-gray-500 mt-2">Todo está al día.</p>
        </div>
      ) : (
        <div className="space-y-4">
          {orders.map(order => (
            <div key={order.id} className="bg-white rounded-2xl shadow-sm border border-gray-100 overflow-hidden hover:border-blue-200 transition-colors">
              <div 
                onClick={() => toggleOrder(order.id)}
                className="p-5 cursor-pointer flex flex-col gap-3 bg-gray-50/50 hover:bg-gray-50 transition-colors"
              >
                <div className="flex flex-col md:flex-row gap-4 justify-between items-start md:items-center">
                  <div className="flex items-center gap-4">
                    <div className="w-12 h-12 bg-blue-100 text-blue-600 rounded-xl flex items-center justify-center font-bold text-lg shrink-0">
                      #{order.id}
                    </div>
                    <div>
                      <h3 className="font-bold text-gray-900 flex items-center gap-2">
                        <Car className="w-4 h-4 text-gray-400" /> {order.vehicle || order.vehiclePlaca || 'Vehículo SD'}
                      </h3>
                      <p className="text-sm text-gray-500 flex items-center gap-2 mt-1">
                        <User className="w-4 h-4" /> {order.clientName || order.clienteNombre || 'Cliente SD'}
                        {(order.serviceType || order.tipoServicio) && (
                          <span className="ml-1 px-2 py-0.5 bg-blue-50 text-blue-600 text-xs font-semibold rounded-full">
                            {order.serviceType || order.tipoServicio}
                          </span>
                        )}
                      </p>
                    </div>
                  </div>
                  <div className="flex flex-col items-end shrink-0">
                    <span className={`px-3 py-1 text-xs font-bold rounded-full border ${order.status === 'EnRevision' ? 'bg-purple-100 text-purple-700 border-purple-200' : 'bg-amber-100 text-amber-700 border-amber-200'}`}>
                      {order.status || 'Pendiente'}
                    </span>
                    <span className="text-xs text-gray-400 mt-2 flex items-center gap-1">
                      <Calendar className="w-3 h-3" /> {(order.entryDate || order.fechaIngreso || '').split('T')[0]}
                    </span>
                  </div>
                </div>

                {/* Observación visible SIN expandir */}
                {(order.descripcion || order.workPerformed) && (
                  <div className="ml-16 flex items-start gap-2 bg-amber-50 border border-amber-100 rounded-xl px-3 py-2">
                    <AlertCircle className="w-4 h-4 text-amber-500 shrink-0 mt-0.5" />
                    <p className="text-sm text-amber-800 font-medium line-clamp-2">
                      {order.descripcion || (order.status !== 'EnRevision' && order.workPerformed ? order.workPerformed : '') || 'Sin observaciones registradas.'}
                    </p>
                  </div>
                )}
              </div>

              {expandedOrders[order.id] && (
                <div className="p-6 border-t border-gray-100">
                  {/* Descripción completa del problema */}
                  <div className="mb-6 bg-amber-50 p-4 rounded-xl border border-amber-100">
                    <h4 className="text-xs font-bold text-amber-800 uppercase tracking-wider mb-2 flex items-center gap-1.5">
                      <AlertCircle className="w-3.5 h-3.5" /> Observaciones del Recepcionista
                    </h4>
                    <p className="text-sm text-gray-800 leading-relaxed whitespace-pre-wrap">
                      {order.descripcion || (order.status !== 'EnRevision' && order.workPerformed ? order.workPerformed : '') || 'Sin observaciones registradas.'}
                    </p>
                  </div>

                  {/* Campo de Diagnóstico del Jefe */}
                  <div className="mb-6 bg-white border-2 border-blue-100 rounded-xl p-4">
                    <label className="block text-sm font-bold text-gray-800 mb-2 flex items-center gap-2">
                      <span className="w-5 h-5 rounded-full bg-blue-600 text-white flex items-center justify-center text-xs font-bold">J</span>
                      Diagnóstico del Jefe de Taller
                      <span className="text-red-500">*</span>
                    </label>
                    <textarea
                      rows={4}
                      value={diagnosticNotes[order.id] !== undefined ? diagnosticNotes[order.id] : (order.workPerformed || '')}
                      onChange={e => setDiagnosticNotes({ ...diagnosticNotes, [order.id]: e.target.value })}
                      placeholder="Describe qué se revisó en el vehículo y qué trabajo se realizará para arreglarlo...
Ej: Se realizó inspección del sistema de frenos. Se detectó desgaste en pastillas delanteras y fuga en el cilindro maestro. Se reemplazarán las pastillas y se sellará el cilindro."
                      className="w-full px-4 py-3 border border-gray-200 bg-gray-50 rounded-xl text-sm text-gray-800 font-medium focus:ring-2 focus:ring-blue-500/30 focus:border-blue-400 outline-none resize-none placeholder:text-gray-400 placeholder:font-normal leading-relaxed"
                    />
                    <p className="text-xs text-gray-400 mt-1.5">Esta descripción quedará registrada en el historial del vehículo y será visible para el recepcionista al generar la factura.</p>
                  </div>

                  <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                    {/* Columna Izquierda: Asignación y Tiempo */}
                    <div className="space-y-4">
                      <div>
                        <label className="block text-sm font-bold text-gray-700 mb-1.5">Mecánico Asignado</label>
                        <select
                          value={selectedMechanics[order.id] || ''}
                          onChange={e => setSelectedMechanics({ ...selectedMechanics, [order.id]: e.target.value })}
                          className="w-full px-4 py-2.5 border border-gray-200 bg-gray-50 rounded-xl text-sm font-medium focus:ring-2 focus:ring-blue-500/30 outline-none"
                        >
                          <option value="">Selecciona un mecánico...</option>
                          {mechanics.map(m => (
                            <option key={m.id} value={m.id}>
                              {m.name} {m.specialties && m.specialties.length > 0 ? `- ${m.specialties.join(', ')}` : ''}
                            </option>
                          ))}
                        </select>
                      </div>
                      <div>
                        <label className="block text-sm font-bold text-gray-700 mb-1.5">Tiempo Estimado (Horas)</label>
                        <input
                          type="number" min="1" step="0.5"
                          value={estimatedHours[order.id] || ''}
                          onChange={e => setEstimatedHours({ ...estimatedHours, [order.id]: e.target.value })}
                          placeholder="Ej: 2.5"
                          className="w-full px-4 py-2.5 border border-gray-200 bg-gray-50 rounded-xl text-sm font-medium focus:ring-2 focus:ring-blue-500/30 outline-none"
                        />
                      </div>
                    </div>

                    {/* Columna Derecha: Repuestos */}
                    <div>
                      <label className="block text-sm font-bold text-gray-700 mb-1.5">Repuestos Requeridos</label>
                      <div className="flex gap-2 mb-3">
                        <select
                          className="flex-1 px-4 py-2.5 border border-gray-200 bg-gray-50 rounded-xl text-sm font-medium focus:ring-2 focus:ring-blue-500/30 outline-none"
                          onChange={e => {
                            handleAddPart(order.id, e.target.value);
                            e.target.value = "";
                          }}
                          defaultValue=""
                        >
                          <option value="" disabled>Añadir repuesto...</option>
                          {partsDb.filter(p => p.stockActual > 0).map(p => (
                            <option key={p.id} value={p.id}>{p.codigo} - {p.descripcion} (Stock: {p.stockActual})</option>
                          ))}
                        </select>
                      </div>

                      <div className="space-y-2 max-h-40 overflow-y-auto">
                        {(selectedParts[order.id] || []).map(p => (
                          <div key={p.partId} className="flex items-center justify-between bg-gray-50 border border-gray-200 p-2 rounded-lg text-sm">
                            <div className="flex-1 truncate pr-2 font-medium text-gray-700">
                              {p.partName}
                            </div>
                            <div className="flex items-center gap-2">
                              <input 
                                type="number" min="1" value={p.quantity}
                                onChange={e => handlePartQtyChange(order.id, p.partId, Number(e.target.value))}
                                className="w-16 px-2 py-1 text-center border border-gray-300 rounded-md bg-white font-medium"
                              />
                              <button onClick={() => handleRemovePart(order.id, p.partId)} className="text-red-500 hover:bg-red-50 p-1.5 rounded-md">
                                <Trash2 className="w-4 h-4" />
                              </button>
                            </div>
                          </div>
                        ))}
                        {(selectedParts[order.id] || []).length === 0 && (
                          <p className="text-xs text-gray-400 italic text-center py-2">No se han añadido repuestos.</p>
                        )}
                      </div>
                    </div>
                  </div>

                  <div className="flex flex-col sm:flex-row gap-3 mt-6 pt-6 border-t border-gray-100">
                    <button
                      onClick={() => handleApprove(order.id)}
                      disabled={submitting[order.id]}
                      className="flex-1 flex items-center justify-center gap-2 px-5 py-3 bg-blue-600 hover:bg-blue-700 disabled:bg-blue-300 text-white rounded-xl text-sm font-bold shadow-sm shadow-blue-600/20 transition-all"
                    >
                      <CheckCircle className="w-4 h-4" /> Aprobar Revisión y Generar Cotización
                    </button>
                    
                    <div className="flex-1 flex gap-2">
                      <input
                        type="text"
                        placeholder="Motivo rechazo..."
                        value={rejectReasons[order.id] || ''}
                        onChange={e => setRejectReasons({ ...rejectReasons, [order.id]: e.target.value })}
                        className="flex-1 px-4 py-3 border border-red-100 bg-red-50/30 rounded-xl text-sm font-medium focus:ring-2 focus:ring-red-500/30 outline-none"
                      />
                      <button
                        onClick={() => handleReject(order.id)}
                        disabled={submitting[order.id]}
                        className="flex items-center justify-center gap-2 px-5 py-3 bg-red-50 hover:bg-red-100 text-red-600 disabled:opacity-50 rounded-xl text-sm font-bold border border-red-100 transition-colors shrink-0"
                      >
                        <XCircle className="w-4 h-4" /> Rechazar
                      </button>
                    </div>
                  </div>

                </div>
              )}
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
