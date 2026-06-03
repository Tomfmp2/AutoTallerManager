import { useEffect, useState } from 'react';
import { CheckCircle, XCircle, AlertCircle, Calendar, Wrench, FileText, DollarSign, ChevronDown, ChevronUp, Package, Clock, User, Search, ArrowDownUp, Settings } from '../../components/icons';

const LiveTimer = ({ startTime, isDelayed }: { startTime: string, isDelayed: boolean }) => {
  const [elapsed, setElapsed] = useState('');
  useEffect(() => {
    const start = new Date(startTime).getTime();
    if (isNaN(start)) return;
    const update = () => {
      const diff = Math.max(0, new Date().getTime() - start);
      const h = Math.floor(diff / (1000 * 60 * 60));
      const m = Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60));
      const s = Math.floor((diff % (1000 * 60)) / 1000);
      setElapsed(`${h}h ${m}m ${s}s`);
    };
    update();
    const interval = setInterval(update, 1000);
    return () => clearInterval(interval);
  }, [startTime]);
  return <span className={`text-sm font-bold ${isDelayed ? 'text-red-600' : 'text-purple-700'}`}>{elapsed}</span>;
};
import { useNavigate } from 'react-router-dom';

const API = 'http://localhost:5219';

interface PendingOrder {
  id: number;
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
  email: string;
}

interface DiagnosticReport {
  id: number;
  isDiagnostic: boolean;
  estimatedHours: number;
  mechanicName: string;
  reportText: string;
  reportParts: any[];
}

interface WaitingPaymentOrder extends PendingOrder {
  invoiceId?: number;
  total?: number;
  paymentStatus?: string;
}

export default function RecepAprobaciones() {
  const [orders, setOrders] = useState<PendingOrder[]>([]);
  const [diagnosticOrders, setDiagnosticOrders] = useState<PendingOrder[]>([]);
  const [waitingPaymentOrders, setWaitingPaymentOrders] = useState<WaitingPaymentOrder[]>([]);
  const [inProcessOrders, setInProcessOrders] = useState<any[]>([]);
  const [inProcessReports, setInProcessReports] = useState<{ [key: number]: any[] }>({});
  const [inProcessInvoices, setInProcessInvoices] = useState<{ [key: number]: any }>({});
  const [waitingPaymentInvoices, setWaitingPaymentInvoices] = useState<{ [key: number]: any }>({});
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  
  const [diagnosticReports, setDiagnosticReports] = useState<Record<number, DiagnosticReport | null>>({});
  const [expandedOrders, setExpandedOrders] = useState<Record<number, boolean>>({});
  const [submitting, setSubmitting] = useState<Record<number, boolean>>({});
  const [msg, setMsg] = useState<{ type: 'ok' | 'err'; text: string } | null>(null);

  // Accordion & Filter states
  const [sectionsOpen, setSectionsOpen] = useState({ new: true, diag: true, pay: true, proc: true });
  const [filters, setFilters] = useState({
    new: { search: '', sort: 'recent' },
    diag: { search: '', sort: 'recent' },
    pay: { search: '', sort: 'recent' },
    proc: { search: '', sort: 'recent' }
  });

  const navigate = useNavigate();
  const token = localStorage.getItem('token');
  const headers = { 'Content-Type': 'application/json', Authorization: `Bearer ${token}` };

  const showMsg = (type: 'ok' | 'err', text: string) => {
    setMsg({ type, text });
    setTimeout(() => setMsg(null), 4500);
  };

  const fetchData = async () => {
    setLoading(true);
    try {
      if (!token) { navigate('/login'); return; }

      const [ordRes, diagRes] = await Promise.all([
        fetch(`${API}/api/recepcion/ordenes/pendientes`, { headers }),
        fetch(`${API}/api/recepcion/ordenes/diagnostico-completado`, { headers })
      ]);

      if (ordRes.ok) setOrders(await ordRes.json());
      else setError('Error al cargar órdenes pendientes.');

      if (diagRes.ok) {
        const dOrders: PendingOrder[] = await diagRes.json();
        setDiagnosticOrders(dOrders);

        // Fetch diagnostic reports
        const reportFetches = dOrders.map(async o => {
          try {
            const rRes = await fetch(`${API}/api/mechanic/${o.id}/reports`, { headers });
            if (rRes.ok) {
              const data = await rRes.json();
              const reports: any[] = data.value || [];
              const diag = reports.find((r: any) => r.isDiagnostic) || null;
              return { id: o.id, report: diag };
            }
          } catch {}
          return { id: o.id, report: null };
        });
        const results = await Promise.all(reportFetches);
        const reportsMap: Record<number, DiagnosticReport | null> = {};
        results.forEach(r => { reportsMap[r.id] = r.report; });
        setDiagnosticReports(reportsMap);
      }



      // Fetch orders waiting for payment approval
      try {
        const wpRes = await fetch(`${API}/api/recepcion/ordenes/esperando-pago`, { headers });
        if (wpRes.ok) {
          const wpData = await wpRes.json();
          const wpOrders = wpData.value || wpData || [];
          setWaitingPaymentOrders(wpOrders);
          
          const wpInvoicesMap: { [key: number]: any } = {};
          await Promise.all(wpOrders.map(async (o: any) => {
            try {
              const iRes = await fetch(`${API}/api/facturas/orden/${o.id}`, { headers });
              if (iRes.ok) { const d = await iRes.json(); wpInvoicesMap[o.id] = d.value ?? d; }
            } catch (err) {}
          }));
          setWaitingPaymentInvoices(wpInvoicesMap);
        }
      } catch {}

      try {
        const allRes = await fetch(`${API}/api/ordenesServicio?PageSize=1000`, { headers });
        if (allRes.ok) {
          let allData = await allRes.json();
          if (allData.value && allData.value.items) allData = allData.value.items;
          else if (allData.items) allData = allData.items;
          else if (allData.value) allData = allData.value;
          if (!Array.isArray(allData)) allData = [];
          
          const active = allData.filter((a: any) => String(a.estado) === '3' || String(a.estado) === 'EnProceso' || String(a.estado) === '4' || String(a.estado) === 'Completada' || a.orderStatus?.nombre === 'EnProceso' || a.estadoOrden === 'EnProceso');
          setInProcessOrders(active);
          
          // Fetch reports and invoices for in-process orders
          const reportsMap: { [key: number]: any[] } = {};
          const invoicesMap: { [key: number]: any } = {};
          await Promise.all(active.map(async (o: any) => {
            try {
              const [rRes, iRes] = await Promise.all([
                fetch(`${API}/api/mechanic/${o.id}/reports`, { headers }),
                fetch(`${API}/api/facturas/orden/${o.id}`, { headers })
              ]);
              if (rRes.ok) {
                const data = await rRes.json();
                reportsMap[o.id] = data.value || data || [];
              }
              if (iRes.ok) { const d = await iRes.json(); invoicesMap[o.id] = d.value ?? d; }
            } catch (err) {}
          }));
          setInProcessReports(reportsMap);
          setInProcessInvoices(invoicesMap);
        }
      } catch (error) {}

    } catch { setError('Error de conexión.'); }
    finally { setLoading(false); }
  };

  useEffect(() => { fetchData(); }, [navigate]);

  const setSubmit = (id: number, val: boolean) => setSubmitting(prev => ({ ...prev, [id]: val }));

  const handleGenerateInvoice = async (orderId: number) => {
    setSubmit(orderId, true);
    try {
      const res = await fetch(`${API}/api/recepcion/ordenes/${orderId}/generar-factura`, {
        method: 'POST', headers
      });
      if (res.ok) { showMsg('ok', '🎉 Factura generada y enviada al cliente para aprobación.'); fetchData(); }
      else { const e = await res.json(); showMsg('err', e.message || 'Error al generar factura.'); }
    } catch { showMsg('err', 'Error de conexión.'); }
    finally { setSubmit(orderId, false); }
  };

  const handleConfirmPayment = async (invoiceId: number, orderId: number) => {
    setSubmit(orderId, true);
    try {
      const res = await fetch(`${API}/api/recepcion/facturas/${invoiceId}/confirmar-pago`, {
        method: 'POST', headers
      });
      if (res.ok) { showMsg('ok', '💰 Pago confirmado. El mantenimiento ha iniciado.'); fetchData(); }
      else { const e = await res.json(); showMsg('err', e.message || 'Error al confirmar pago.'); }
    } catch { showMsg('err', 'Error de conexión.'); }
    finally { setSubmit(orderId, false); }
  };

  const toggleExpand = (id: number) => setExpandedOrders(prev => ({ ...prev, [id]: !prev[id] }));

  const toggleSection = (section: 'new' | 'diag' | 'pay' | 'proc') => {
    setSectionsOpen(prev => ({ ...prev, [section]: !prev[section] }));
  };

  const setFilter = (section: 'new' | 'diag' | 'pay' | 'proc', key: 'search' | 'sort', value: string) => {
    setFilters(prev => ({
      ...prev,
      [section]: { ...prev[section], [key]: value }
    }));
  };

  const getFilteredOrders = <T extends PendingOrder>(list: T[], section: 'new' | 'diag' | 'pay'): T[] => {
    const { search, sort } = filters[section];
    const s = search.toLowerCase();
    
    let result = list.filter(o => 
      (o.clientName || o.clienteNombre || '').toLowerCase().includes(s) ||
      (o.id.toString().includes(s)) ||
      (o.vehicle || '').toLowerCase().includes(s) ||
      (o.licensePlate || o.vehiclePlaca || '').toLowerCase().includes(s)
    );

    result = result.sort((a, b) => {
      const dateA = new Date(a.entryDate || a.fechaIngreso || a.scheduledDate || 0).getTime() || a.id;
      const dateB = new Date(b.entryDate || b.fechaIngreso || b.scheduledDate || 0).getTime() || b.id;
      if (sort === 'oldest') return dateA - dateB;
      return dateB - dateA;
    });

    return result;
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[50vh]">
        <div className="animate-spin w-10 h-10 border-4 border-blue-600 border-t-transparent rounded-full" />
      </div>
    );
  }

  if (error) {
    return (
      <div className="flex flex-col items-center justify-center min-h-[50vh] text-center">
        <AlertCircle className="w-12 h-12 text-red-500 mb-4" />
        <p className="text-gray-500">{error}</p>
      </div>
    );
  }

  const filteredOrders = getFilteredOrders(orders, 'new');
  const filteredDiagnostic = getFilteredOrders(diagnosticOrders, 'diag');
  const filteredPayment = getFilteredOrders(waitingPaymentOrders, 'pay');

  const filteredProc = inProcessOrders.filter(o => {
    const search = filters.proc.search.toLowerCase();
    return (
      (o.id && String(o.id).includes(search)) ||
      (o.clienteNombre && o.clienteNombre.toLowerCase().includes(search)) ||
      (o.vehiclePlaca && o.vehiclePlaca.toLowerCase().includes(search))
    );
  }).sort((a, b) => {
    if (filters.proc.sort === 'recent') return b.id - a.id;
    return a.id - b.id;
  });

  const totalPending = orders.length + diagnosticOrders.length + waitingPaymentOrders.length + inProcessOrders.length;
  console.log('waitingPaymentOrders:', waitingPaymentOrders);
  console.log('waitingPaymentInvoices:', waitingPaymentInvoices);

  return (
    <div className="max-w-5xl mx-auto space-y-6 pb-12">

      {/* Toast */}
      {msg && (
        <div className={`fixed top-6 right-6 z-50 px-5 py-3 rounded-xl font-semibold shadow-xl animate-fade-in ${
          msg.type === 'ok' ? 'bg-emerald-500 text-white' : 'bg-red-500 text-white'
        }`}>
          {msg.text}
        </div>
      )}

      {/* Header */}
      <div className="flex items-center justify-between mb-8">
        <div>
          <h2 className="text-3xl font-black text-gray-900">Aprobaciones y Flujo</h2>
          <p className="text-gray-500 mt-1 font-medium">Gestiona Revisiones, diagnósticos, facturas y pagos</p>
        </div>
        <span className="bg-amber-100 text-amber-700 text-sm font-bold px-4 py-2 rounded-full border border-amber-200 shadow-sm">
          {totalPending} pendiente{totalPending !== 1 ? 's' : ''}
        </span>
      </div>

      {/* ───────────────────── SECCIÓN 2: DIAGNÓSTICO COMPLETADO ───────────────────── */}
      <section className="bg-white rounded-3xl shadow-sm border border-gray-100 overflow-hidden transition-all">
        <button 
          onClick={() => toggleSection('diag')}
          className={`w-full flex items-center justify-between p-6 bg-blue-50/50 hover:bg-blue-50 transition-colors ${sectionsOpen.diag ? 'border-b border-blue-100' : ''}`}
        >
          <div className="flex items-center gap-3">
            <div className="w-10 h-10 rounded-2xl bg-blue-100 text-blue-600 flex items-center justify-center">
              <FileText className="w-5 h-5" />
            </div>
            <div className="text-left">
              <h3 className="text-xl font-bold text-gray-800 flex items-center gap-2">
                Diagnósticos Listos → Generar Factura 
                <span className="bg-blue-500 text-white text-xs font-bold px-2 py-0.5 rounded-full">{diagnosticOrders.length}</span>
              </h3>
              <p className="text-sm text-gray-500 font-medium">Reportes de mecánicos listos para ser cotizados y enviados</p>
            </div>
          </div>
          <div className="p-2 bg-white rounded-full shadow-sm text-gray-400">
            {sectionsOpen.diag ? <ChevronUp className="w-5 h-5" /> : <ChevronDown className="w-5 h-5" />}
          </div>
        </button>

        {sectionsOpen.diag && (
          <div className="p-6 bg-gray-50/30">
            <div className="flex flex-col sm:flex-row gap-3 mb-6">
              <div className="relative flex-1">
                <Search className="w-4 h-4 absolute left-4 top-1/2 -translate-y-1/2 text-gray-400" />
                <input 
                  type="text" 
                  placeholder="Buscar por ID, cliente, vehículo o placa..." 
                  value={filters.diag.search}
                  onChange={e => setFilter('diag', 'search', e.target.value)}
                  className="w-full pl-10 pr-4 py-2.5 bg-white border border-gray-200 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none text-sm font-medium"
                />
              </div>
              <div className="relative w-full sm:w-48">
                <ArrowDownUp className="w-4 h-4 absolute left-4 top-1/2 -translate-y-1/2 text-gray-400" />
                <select 
                  value={filters.diag.sort}
                  onChange={e => setFilter('diag', 'sort', e.target.value)}
                  className="w-full pl-10 pr-4 py-2.5 bg-white border border-gray-200 rounded-xl focus:ring-2 focus:ring-blue-500 outline-none text-sm font-medium appearance-none cursor-pointer"
                >
                  <option value="recent">Más recientes</option>
                  <option value="oldest">Más antiguas</option>
                </select>
              </div>
            </div>

            {filteredDiagnostic.length === 0 ? (
              <div className="bg-white rounded-2xl p-10 border border-dashed border-gray-200 flex flex-col items-center text-center">
                <FileText className="w-10 h-10 text-gray-300 mb-3" />
                <p className="text-gray-500 font-medium">No hay diagnósticos en esta sección</p>
              </div>
            ) : (
              <div className="space-y-4">
                {filteredDiagnostic.map(order => {
                  const report = diagnosticReports[order.id];
                  return (
                    <div key={order.id} className="bg-white rounded-2xl shadow-sm border border-blue-100 overflow-hidden hover:border-blue-300 transition-colors">
                      <div className="flex items-center justify-between px-5 py-3 bg-blue-50/50 border-b border-blue-50">
                        <div className="flex items-center gap-2">
                          <span className="w-2 h-2 rounded-full bg-blue-500"></span>
                          <span className="text-xs font-bold text-blue-700 uppercase tracking-wide">ID: #{order.id} · Diagnóstico Completado</span>
                        </div>
                      </div>

                      <div className="p-5">
                        <div className="mb-5">
                          <h4 className="font-bold text-gray-900 text-lg mb-1">{order.serviceType || order.tipoServicio}</h4>
                          <p className="text-sm text-gray-600 flex items-center gap-2 mt-1">
                            <User className="w-4 h-4 text-gray-400" /> <span className="font-semibold">{order.clientName || order.clienteNombre || 'Sin cliente'}</span>
                          </p>
                          <p className="text-sm text-gray-600 flex items-center gap-2 mt-1">
                            <Wrench className="w-4 h-4 text-gray-400" />{order.vehicle || 'Vehículo'} · <span className="font-semibold">{order.licensePlate || order.vehiclePlaca}</span>
                          </p>
                        </div>

                        {report && (
                          <div className="bg-blue-50/50 border border-blue-100 rounded-2xl p-5 mb-5 space-y-4">
                            <h5 className="font-bold text-blue-800 flex items-center gap-2">
                              <FileText className="w-5 h-5 text-blue-600" /> Reporte del Mecánico
                            </h5>
                            <p className="text-sm text-gray-700 leading-relaxed bg-white p-3 rounded-xl border border-blue-50">{report.reportText}</p>
                            <div className="flex gap-4 text-sm text-blue-700 font-medium bg-blue-100/50 p-3 rounded-xl inline-flex flex-wrap">
                              <span className="flex items-center gap-1.5"><User className="w-4 h-4" />{report.mechanicName}</span>
                              <span className="flex items-center gap-1.5"><Clock className="w-4 h-4" />{report.estimatedHours} h estimadas</span>
                            </div>
                            {report.reportParts && report.reportParts.length > 0 && (
                              <div className="pt-2">
                                <p className="text-sm font-bold text-blue-800 mb-3 flex items-center gap-2">
                                  <Package className="w-4 h-4" /> Repuestos requeridos:
                                </p>
                                <div className="space-y-2">
                                  {report.reportParts.map((rp, i) => (
                                    <div key={i} className="flex justify-between items-center text-sm text-gray-700 bg-white rounded-xl px-4 py-3 border border-blue-100 shadow-sm">
                                      <span className="font-medium">{rp.partName} <span className="text-gray-400 font-normal ml-2">× {rp.quantity}</span></span>
                                      <span className="font-bold">${(rp.unitPrice * rp.quantity).toFixed(2)}</span>
                                    </div>
                                  ))}
                                </div>
                              </div>
                            )}
                          </div>
                        )}

                        {!report && (
                          <div className="bg-amber-50 border border-amber-100 rounded-xl p-4 mb-5 text-sm font-medium text-amber-700 flex items-center gap-3">
                            <AlertCircle className="w-5 h-5 shrink-0" /> 
                            <span>Esperando a que el mecánico envíe el reporte de diagnóstico detallado...</span>
                          </div>
                        )}

                        <button
                          onClick={() => handleGenerateInvoice(order.id)}
                          disabled={!report || submitting[order.id]}
                          className="w-full flex items-center justify-center gap-2 py-3.5 bg-blue-600 hover:bg-blue-700 disabled:bg-blue-300 text-white rounded-xl font-bold transition-colors shadow-lg shadow-blue-600/20"
                        >
                          <FileText className="w-5 h-5" />
                          {submitting[order.id] ? 'Generando Factura...' : 'Generar Factura y Enviar al Cliente'}
                        </button>
                      </div>
                    </div>
                  );
                })}
              </div>
            )}
          </div>
        )}
      </section>

      {/* ───────────────────── SECCIÓN 3: ESPERANDO PAGO ───────────────────── */}
      <section className="bg-white rounded-3xl shadow-sm border border-gray-100 overflow-hidden transition-all">
        <button 
          onClick={() => toggleSection('pay')}
          className={`w-full flex items-center justify-between p-6 bg-emerald-50/50 hover:bg-emerald-50 transition-colors ${sectionsOpen.pay ? 'border-b border-emerald-100' : ''}`}
        >
          <div className="flex items-center gap-3">
            <div className="w-10 h-10 rounded-2xl bg-emerald-100 text-emerald-600 flex items-center justify-center">
              <DollarSign className="w-5 h-5" />
            </div>
            <div className="text-left">
              <h3 className="text-xl font-bold text-gray-800 flex items-center gap-2">
                Factura Aprobada → Confirmar Pago 
                <span className="bg-emerald-500 text-white text-xs font-bold px-2 py-0.5 rounded-full">{waitingPaymentOrders.length}</span>
              </h3>
              <p className="text-sm text-gray-500 font-medium">Facturas aprobadas por clientes en espera de verificación de pago</p>
            </div>
          </div>
          <div className="p-2 bg-white rounded-full shadow-sm text-gray-400">
            {sectionsOpen.pay ? <ChevronUp className="w-5 h-5" /> : <ChevronDown className="w-5 h-5" />}
          </div>
        </button>

        {sectionsOpen.pay && (
          <div className="p-6 bg-gray-50/30">
            <div className="flex flex-col sm:flex-row gap-3 mb-6">
              <div className="relative flex-1">
                <Search className="w-4 h-4 absolute left-4 top-1/2 -translate-y-1/2 text-gray-400" />
                <input 
                  type="text" 
                  placeholder="Buscar por ID, cliente, vehículo o placa..." 
                  value={filters.pay.search}
                  onChange={e => setFilter('pay', 'search', e.target.value)}
                  className="w-full pl-10 pr-4 py-2.5 bg-white border border-gray-200 rounded-xl focus:ring-2 focus:ring-emerald-500 outline-none text-sm font-medium"
                />
              </div>
              <div className="relative w-full sm:w-48">
                <ArrowDownUp className="w-4 h-4 absolute left-4 top-1/2 -translate-y-1/2 text-gray-400" />
                <select 
                  value={filters.pay.sort}
                  onChange={e => setFilter('pay', 'sort', e.target.value)}
                  className="w-full pl-10 pr-4 py-2.5 bg-white border border-gray-200 rounded-xl focus:ring-2 focus:ring-emerald-500 outline-none text-sm font-medium appearance-none cursor-pointer"
                >
                  <option value="recent">Más recientes</option>
                  <option value="oldest">Más antiguas</option>
                </select>
              </div>
            </div>

            {filteredPayment.length === 0 ? (
              <div className="bg-white rounded-2xl p-10 border border-dashed border-gray-200 flex flex-col items-center text-center">
                <DollarSign className="w-10 h-10 text-gray-300 mb-3" />
                <p className="text-gray-500 font-medium">No hay pagos pendientes en esta sección</p>
              </div>
            ) : (
              <div className="space-y-4">
                {filteredPayment.map(order => {
                  const invoice = waitingPaymentInvoices[order.id];
                  return (
                  <div key={order.id} className="bg-white rounded-2xl shadow-sm border border-emerald-100 overflow-hidden hover:border-emerald-300 transition-colors">
                    <div className="flex items-center justify-between px-5 py-3 bg-emerald-50/50 border-b border-emerald-50">
                      <div className="flex items-center gap-2">
                        <span className="w-2 h-2 rounded-full bg-emerald-500"></span>
                        <span className="text-xs font-bold text-emerald-700 uppercase tracking-wide">
                          ID: #{order.id} · {order.paymentStatus === 'AprobadaPorCliente' ? 'Cliente Aprobó' : 'Esperando Aprobación Cliente'}
                        </span>
                      </div>
                      {order.total && (
                        <span className="text-lg font-black text-emerald-700 bg-emerald-100 px-3 py-1 rounded-xl border border-emerald-200 shadow-sm">${order.total.toFixed(2)}</span>
                      )}
                    </div>
                    <div className="p-5">
                      <div className="mb-5">
                        <h4 className="font-bold text-gray-900 text-lg mb-1">{order.serviceType || order.tipoServicio}</h4>
                        <p className="text-sm text-gray-600 flex items-center gap-2 mt-1">
                          <User className="w-4 h-4 text-gray-400" /> <span className="font-semibold">{order.clientName || order.clienteNombre || 'Sin cliente'}</span>
                        </p>
                        <p className="text-sm text-gray-600 flex items-center gap-2 mt-1">
                          <Wrench className="w-4 h-4 text-gray-400" />{order.vehicle || 'Vehículo'} · <span className="font-semibold">{order.licensePlate || order.vehiclePlaca}</span>
                        </p>
                      </div>

                      {invoice && (
                        <div className="mt-4 bg-gray-50 rounded-xl border border-gray-100 overflow-hidden mb-5">
                          <table className="w-full text-sm">
                            <thead>
                              <tr className="bg-gray-100 text-gray-600 text-xs font-bold">
                                <th className="px-4 py-2 text-left">Concepto</th>
                                <th className="px-4 py-2 text-center">Cant.</th>
                                <th className="px-4 py-2 text-right">Precio</th>
                                <th className="px-4 py-2 text-right">Total</th>
                              </tr>
                            </thead>
                            <tbody className="divide-y divide-gray-100">
                              {invoice.detalles && invoice.detalles.map((rp: any, i: number) => (
                                <tr key={i} className="hover:bg-gray-50">
                                  <td className="px-4 py-2.5 text-gray-700">{rp.concepto}</td>
                                  <td className="px-4 py-2.5 text-center text-gray-600">{rp.cantidad}</td>
                                  <td className="px-4 py-2.5 text-right text-gray-600">${rp.precioUnitario?.toFixed(2) || '0.00'}</td>
                                  <td className="px-4 py-2.5 text-right font-semibold text-gray-800">${rp.subtotal?.toFixed(2) || '0.00'}</td>
                                </tr>
                              ))}
                            </tbody>
                            <tfoot className="bg-gray-50 border-t border-gray-200 text-sm">
                              <tr>
                                <td colSpan={3} className="px-4 py-2 text-right font-semibold text-gray-600">Subtotal</td>
                                <td className="px-4 py-2 text-right font-semibold text-gray-800">
                                  ${invoice.subtotal?.toFixed(2) || '0.00'}
                                </td>
                              </tr>
                              <tr>
                                <td colSpan={3} className="px-4 py-2 text-right text-gray-500">IVA (19%)</td>
                                <td className="px-4 py-2 text-right text-gray-600">
                                  ${invoice.iva?.toFixed(2) || '0.00'}
                                </td>
                              </tr>
                              <tr className="font-black">
                                <td colSpan={3} className="px-4 py-3 text-right text-gray-900 text-base">TOTAL</td>
                                <td className="px-4 py-3 text-right text-gray-900 text-base">
                                  ${invoice.total?.toFixed(2) || '0.00'}
                                </td>
                              </tr>
                            </tfoot>
                          </table>
                        </div>
                      )}

                      {order.invoiceId ? (
                        <button
                          onClick={() => handleConfirmPayment(order.invoiceId!, order.id)}
                          disabled={submitting[order.id]}
                          className="mt-2 w-full flex items-center justify-center gap-2 py-3.5 bg-emerald-600 hover:bg-emerald-700 disabled:bg-emerald-300 text-white rounded-xl font-bold text-sm transition-colors shadow-lg shadow-emerald-600/20"
                        >
                          <DollarSign className="w-5 h-5" />
                          {submitting[order.id] ? 'Confirmando...' : 'Confirmar Recepción de Pago e Iniciar Mantenimiento'}
                        </button>
                      ) : (
                        <div className="mt-2 flex items-center gap-3 text-sm font-medium text-amber-700 bg-amber-50 rounded-xl p-4 border border-amber-100">
                          <Clock className="w-5 h-5 shrink-0" />
                          Esperando que el cliente apruebe la factura generada desde su plataforma...
                        </div>
                      )}
                    </div>
                  </div>
                )})}
              </div>
            )}
          </div>
        )}
      </section>

      <section className="bg-white rounded-3xl shadow-sm border border-gray-100 overflow-hidden transition-all">
        <button 
          onClick={() => toggleSection('proc')}
          className={`w-full flex items-center justify-between p-6 bg-purple-50/50 hover:bg-purple-50 transition-colors ${sectionsOpen.proc ? 'border-b border-purple-100' : ''}`}
        >
          <div className="flex items-center gap-3">
            <div className="w-10 h-10 rounded-2xl bg-purple-100 text-purple-600 flex items-center justify-center">
              <Settings className="w-5 h-5" />
            </div>
            <div className="text-left">
              <h3 className="text-xl font-bold text-gray-800 flex items-center gap-2">
                Historial de Vehículos en Proceso 
                <span className="bg-purple-500 text-white text-xs font-bold px-2 py-0.5 rounded-full">{inProcessOrders.length}</span>
              </h3>
              <p className="text-sm text-gray-500 font-medium">Vehículos actualmente en reparación en el taller</p>
            </div>
          </div>
          <div className="p-2 bg-white rounded-full shadow-sm text-gray-400">
            {sectionsOpen.proc ? <ChevronUp className="w-5 h-5" /> : <ChevronDown className="w-5 h-5" />}
          </div>
        </button>

        {sectionsOpen.proc && (
          <div className="p-6 bg-gray-50/30">
            <div className="flex flex-col sm:flex-row gap-3 mb-6">
              <div className="relative flex-1">
                <Search className="w-4 h-4 absolute left-4 top-1/2 -translate-y-1/2 text-gray-400" />
                <input 
                  type="text" 
                  placeholder="Buscar por ID, cliente, vehículo o placa..." 
                  value={filters.proc.search}
                  onChange={e => setFilter('proc', 'search', e.target.value)}
                  className="w-full pl-10 pr-4 py-2.5 bg-white border border-gray-200 rounded-xl focus:ring-2 focus:ring-purple-500 outline-none text-sm font-medium"
                />
              </div>
              <div className="relative w-full sm:w-48">
                <ArrowDownUp className="w-4 h-4 absolute left-4 top-1/2 -translate-y-1/2 text-gray-400" />
                <select 
                  value={filters.proc.sort}
                  onChange={e => setFilter('proc', 'sort', e.target.value)}
                  className="w-full pl-10 pr-4 py-2.5 bg-white border border-gray-200 rounded-xl focus:ring-2 focus:ring-purple-500 outline-none text-sm font-medium appearance-none cursor-pointer"
                >
                  <option value="recent">Más recientes</option>
                  <option value="oldest">Más antiguas</option>
                </select>
              </div>
            </div>

            {filteredProc.length === 0 ? (
              <div className="bg-white rounded-2xl p-10 border border-dashed border-gray-200 flex flex-col items-center text-center">
                <Settings className="w-10 h-10 text-gray-300 mb-3" />
                <p className="text-gray-500 font-medium">No hay vehículos en reparación en este momento</p>
              </div>
            ) : (
              <div className="space-y-4">
                {filteredProc.map(order => {
                  const reports = inProcessReports[order.id] || [];
                  const latestReport = reports.length > 0 ? reports[reports.length - 1] : null;
                  const invoice = inProcessInvoices[order.id];
                  
                  // Compute elapsed time or remaining time if we have actualStartDate
                  const startStr = order.actualStartDate || order.fechaIngreso || new Date().toISOString();
                  const start = new Date(startStr);
                  const now = new Date();
                  const diffHours = (now.getTime() - start.getTime()) / (1000 * 60 * 60);
                  const isDelayed = latestReport && latestReport.estimatedHours && diffHours > latestReport.estimatedHours;
                  
                  return (
                    <div key={order.id} className="bg-white rounded-2xl shadow-sm border border-purple-100 overflow-hidden hover:border-purple-300 transition-colors">
                      <div 
                        className="flex items-center justify-between px-5 py-3 bg-purple-50/50 border-b border-purple-50 cursor-pointer hover:bg-purple-100/50 transition-colors"
                        onClick={() => toggleExpand(order.id)}
                      >
                        <div className="flex items-center gap-2">
                          <span className="w-2 h-2 rounded-full bg-purple-500"></span>
                          <span className="text-xs font-bold text-purple-700 uppercase tracking-wide">ID: #{order.id} · En Proceso</span>
                        </div>
                        <div className="flex items-center gap-2 text-purple-600">
                          <span className="text-xs font-bold">{expandedOrders[order.id] ? 'Ocultar detalles' : 'Ver detalles'}</span>
                          {expandedOrders[order.id] ? <ChevronUp className="w-4 h-4" /> : <ChevronDown className="w-4 h-4" />}
                        </div>
                      </div>

                      <div className="p-5">
                        <div className="flex items-start justify-between gap-4 mb-3">
                          <div>
                            <h4 className="font-bold text-gray-900 text-lg mb-1">{order.tipoServicio || 'Mantenimiento'}</h4>
                            <p className="text-sm text-gray-600 flex items-center gap-2 mt-1">
                              <User className="w-4 h-4 text-gray-400" /> <span className="font-semibold">{order.clienteNombre || 'Sin cliente'}</span>
                            </p>
                            <p className="text-sm text-gray-600 flex items-center gap-2 mt-1">
                              <Wrench className="w-4 h-4 text-gray-400" />Vehículo · <span className="font-semibold">{order.vehiclePlaca || 'Sin placa'}</span>
                            </p>
                            <p className="text-sm text-purple-600 flex items-center gap-2 mt-1 font-medium">
                              <Settings className="w-4 h-4" /> Mecánico: {order.mecanicoNombre || 'Asignado'}
                            </p>
                          </div>
                        </div>

                        {(expandedOrders[order.id] || true) && (
                          <div className="mt-5 border-t border-gray-100 pt-5">
                            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                              {/* Invoice / Financials Section */}
                              <div className="bg-emerald-50/50 rounded-2xl p-5 border border-emerald-100">
                                <h5 className="font-bold text-emerald-800 flex items-center gap-2 mb-4">
                                  <DollarSign className="w-5 h-5 text-emerald-600" />
                                  Factura Aprobada (Cotización)
                                </h5>
                                <div className="space-y-3 text-sm text-emerald-900">
                                  <div className="flex justify-between font-medium">
                                    <span>Monto Total Facturado:</span>
                                    <span className="text-emerald-700 font-bold">${invoice?.total?.toFixed(2) || order.montoEstimado?.toFixed(2) || '0.00'}</span>
                                  </div>
                                  <div className="flex justify-between font-medium text-xs text-emerald-700/80">
                                    <span>Mano de Obra:</span>
                                    <span>${invoice?.manoDeObra?.toFixed(2) || '0.00'}</span>
                                  </div>
                                  <div className="flex justify-between font-medium text-xs text-emerald-700/80">
                                    <span>Subtotal Repuestos:</span>
                                    <span>${invoice?.montoRepuestos?.toFixed(2) || '0.00'}</span>
                                  </div>
                                  {invoice && invoice.detalles && invoice.detalles.length > 0 ? (
                                    <div className="pt-2 border-t border-emerald-100/50 mt-2">
                                      <p className="font-bold mb-2">Repuestos Facturados:</p>
                                      {invoice.detalles.map((rp: any, i: number) => (
                                        <div key={i} className="flex justify-between py-1 border-b border-emerald-50/50 last:border-0 text-xs">
                                          <span>{rp.concepto} <span className="text-gray-400">×{rp.cantidad}</span></span>
                                          <span className="font-bold">${rp.subtotal?.toFixed(2)}</span>
                                        </div>
                                      ))}
                                    </div>
                                  ) : (
                                    <p className="text-xs text-emerald-600/70 italic mt-2 border-t border-emerald-100/50 pt-2">No se detallan repuestos extra en la base de datos.</p>
                                  )}
                                </div>
                              </div>

                              {/* Time & Reports Section */}
                              <div className="bg-purple-50/50 border border-purple-100 rounded-2xl p-5 flex flex-col h-full">
                                <h5 className="font-bold text-purple-800 flex items-center gap-2 mb-4">
                                  <Clock className="w-5 h-5 text-purple-600" /> Tiempo y Avances
                                </h5>
                                <div className="flex justify-between items-center bg-white border border-purple-50 p-3 rounded-xl mb-4 shadow-sm">
                                  <span className="text-sm font-medium text-gray-700">Tiempo transcurrido:</span>
                                  <LiveTimer startTime={startStr} isDelayed={isDelayed} />
                                </div>

                                {reports.length > 0 ? (
                                  <div className="space-y-3 flex-1 overflow-y-auto pr-2" style={{ maxHeight: '200px' }}>
                                    {reports.map((r: any, idx: number) => (
                                      <div key={idx} className="bg-white p-3 rounded-xl border border-purple-50 text-sm">
                                        <div className="flex justify-between items-start mb-1 text-xs">
                                          <span className="font-bold text-purple-700">Reporte #{idx + 1}</span>
                                          {r.hoursWorked && <span className="text-gray-500 font-medium bg-gray-50 px-2 py-0.5 rounded-full">{r.hoursWorked} hrs emp.</span>}
                                        </div>
                                        <p className="text-gray-700">{r.reportText || r.notes}</p>
                                      </div>
                                    ))}
                                  </div>
                                ) : (
                                  <div className="bg-amber-50 border border-amber-100 rounded-xl p-4 text-sm font-medium text-amber-700 flex items-center gap-3">
                                    <AlertCircle className="w-5 h-5 shrink-0" /> 
                                    <span>El mecánico aún no ha subido reportes.</span>
                                  </div>
                                )}
                              </div>
                            </div>
                          </div>
                        )}
                      </div>
                    </div>
                  );
                })}
              </div>
            )}
          </div>
        )}
      </section>

    </div>
  );
}



