import { useEffect, useState } from 'react';
import { Clock, Wrench, ChevronRight, Activity, FileText, CheckCircle, Package } from '../../components/icons';

const API = 'http://localhost:5219';

interface ClientOrderCardProps {
  order: any;
  statusCls: string;
  activeTab: string;
}

export default function ClientOrderCard({ order, statusCls, activeTab }: ClientOrderCardProps) {
  const [reports, setReports] = useState<any[]>([]);
  const [expanded, setExpanded] = useState(false);
  const [elapsedTime, setElapsedTime] = useState<string>('');
  const [timerStatus, setTimerStatus] = useState<'good'|'warning'|'danger'>('good');

  useEffect(() => {
    if (expanded) {
      fetch(`${API}/api/mechanic/${order.id}/reports`)
        .then(res => res.ok ? res.json() : [])
        .then(data => setReports(data.value || data || []))
        .catch(console.error);
    }
  }, [expanded, order.id]);

  useEffect(() => {
    if (order.actualStartDate && order.status === 'EnProceso') {
      const estimatedHours = reports.find(r => r.isDiagnostic)?.estimatedHours || 1;
      const estimatedMs = estimatedHours * 60 * 60 * 1000;

      const updateTimer = () => {
        const start = new Date(order.actualStartDate).getTime();
        const now = Date.now();
        const diffMs = now - start;
        
        const hours = Math.floor(diffMs / (1000 * 60 * 60));
        const mins = Math.floor((diffMs % (1000 * 60 * 60)) / (1000 * 60));
        const secs = Math.floor((diffMs % (1000 * 60)) / 1000);
        
        const formatted = `${hours.toString().padStart(2, '0')}:${mins.toString().padStart(2, '0')}:${secs.toString().padStart(2, '0')}`;
        setElapsedTime(formatted);

        const ratio = diffMs / estimatedMs;
        if (ratio > 0.9) setTimerStatus('danger');
        else if (ratio > 0.75) setTimerStatus('warning');
        else setTimerStatus('good');
      };

      const interval = setInterval(updateTimer, 1000);
      updateTimer(); // initial calc

      return () => clearInterval(interval);
    }
  }, [order.actualStartDate, order.status, reports]);

  const diagnostic = reports.find(r => r.isDiagnostic);
  const mechanicUpdates = reports.filter(r => !r.isDiagnostic);

  return (
    <div className="bg-white rounded-2xl shadow-sm border border-gray-100 hover:shadow-md transition-shadow overflow-hidden">
      <div 
        className={`p-5 cursor-pointer ${expanded ? 'bg-gray-50' : ''}`}
        onClick={() => setExpanded(!expanded)}
      >
        <div className="flex items-start gap-4">
          <div className={`w-11 h-11 rounded-xl flex items-center justify-center shrink-0 ${
            activeTab === 'historial' ? 'bg-green-50' : 'bg-blue-50'
          }`}>
            {activeTab === 'historial'
              ? <CheckCircle className="w-6 h-6 text-green-500" />
              : <Activity className="w-6 h-6 text-blue-500" />}
          </div>
          <div className="flex-1 min-w-0">
            <div className="flex items-center gap-3 flex-wrap">
              <h4 className="font-bold text-gray-800">{order.serviceType}</h4>
              <span className={`text-xs font-semibold px-2.5 py-0.5 rounded-full ${statusCls}`}>
                {order.status?.replace(/([A-Z])/g, ' $1').trim()}
              </span>
            </div>
            <p className="text-sm text-gray-500 mt-1 flex items-center gap-1.5">
              <Wrench className="w-3.5 h-3.5 shrink-0" />
              {order.vehicle} · <span className="font-semibold">{order.licensePlate}</span>
            </p>
            {order.workPerformed && !expanded && (
              <p className="text-sm text-gray-400 mt-2 line-clamp-2">{order.workPerformed}</p>
            )}
            <div className="flex flex-wrap gap-4 mt-2 text-xs text-gray-400 font-medium">
              <span>📅 {order.entryDate}</span>
              {order.scheduledDate && <span>🗓️ <span className="text-blue-600">{order.scheduledDate}</span></span>}
              {order.deliveryDate && <span>✅ {order.deliveryDate}</span>}
              {order.mechanic && <span>🔧 {order.mechanic}</span>}
              {elapsedTime && (
                <span className={`flex items-center gap-1 font-bold ${
                  timerStatus === 'good' ? 'text-green-600' : 
                  timerStatus === 'warning' ? 'text-orange-600' : 'text-red-600'
                }`}>
                  <Clock className="w-3 h-3" /> Tiempo en proceso: {elapsedTime}
                </span>
              )}
            </div>
          </div>
          <ChevronRight className={`w-5 h-5 text-gray-400 shrink-0 mt-1 transition-transform ${expanded ? 'rotate-90' : ''}`} />
        </div>
      </div>

      {expanded && (
        <div className="p-5 border-t border-gray-100 bg-white space-y-6">
          {/* Diagnostic from Jefe de Taller */}
          {diagnostic && (
            <div className="bg-blue-50 rounded-xl p-4 border border-blue-100">
              <h5 className="font-bold text-blue-800 flex items-center gap-2 mb-2">
                <FileText className="w-4 h-4" /> Diagnóstico Inicial (Jefe de Taller)
              </h5>
              <p className="text-sm text-blue-900">{diagnostic.reportText}</p>
              {diagnostic.estimatedHours && (
                <p className="text-xs text-blue-700 mt-2 font-semibold">
                  ⏱️ Tiempo estimado: {diagnostic.estimatedHours} horas
                </p>
              )}
            </div>
          )}

          {/* Parts Used */}
          {order.parts && order.parts.length > 0 && (
            <div>
              <h5 className="font-bold text-gray-800 flex items-center gap-2 mb-3">
                <Package className="w-4 h-4 text-gray-500" /> Repuestos Asignados
              </h5>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                {order.parts.map((p: any, idx: number) => (
                  <div key={idx} className="flex items-center justify-between p-3 rounded-lg bg-gray-50 border border-gray-100">
                    <div>
                      <p className="text-xs font-bold text-gray-500">{p.codigo}</p>
                      <p className="text-sm text-gray-800 font-medium">{p.descripcion}</p>
                    </div>
                    <span className="text-xs font-black bg-white px-2 py-1 rounded-md border border-gray-200 shadow-sm">
                      x{p.cantidad}
                    </span>
                  </div>
                ))}
              </div>
            </div>
          )}

          {/* Mechanic Reports */}
          {mechanicUpdates.length > 0 && (
            <div>
              <h5 className="font-bold text-gray-800 flex items-center gap-2 mb-4">
                <Wrench className="w-4 h-4 text-gray-500" /> Avances del Mecánico
              </h5>
              <div className="space-y-4 relative before:absolute before:inset-y-0 before:left-[11px] before:w-[2px] before:bg-gray-100">
                {mechanicUpdates.map((r: any) => (
                  <div key={r.id} className="relative pl-8">
                    <div className="absolute left-0 top-1 w-[24px] h-[24px] bg-white border-2 border-blue-500 rounded-full flex items-center justify-center z-10">
                      <div className="w-2 h-2 bg-blue-500 rounded-full"></div>
                    </div>
                    <div className="bg-gray-50 rounded-xl p-3 border border-gray-100">
                      <p className="text-sm text-gray-800">{r.reportText}</p>
                      <p className="text-xs text-gray-400 mt-1 font-medium">
                        {new Date(r.createdAt).toLocaleString()}
                      </p>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          )}

          {/* Finalizado Message */}
          {(order.status === 'Finalizado' || order.status === 'Entregado') && (
            <div className="mt-4 bg-green-50 border border-green-200 rounded-xl p-4 flex items-center gap-3">
              <CheckCircle className="w-8 h-8 text-green-500 shrink-0" />
              <div>
                <p className="font-black text-green-800">¡Reparación finalizada!</p>
                <p className="text-sm text-green-700">Tu vehículo está listo. Puedes pasar a retirarlo por el taller.</p>
              </div>
            </div>
          )}

          {reports.length === 0 && !order.parts?.length && order.status !== 'Finalizado' && (
            <p className="text-sm text-gray-500 text-center italic py-4">Aún no hay reportes ni detalles adicionales para esta orden.</p>
          )}
        </div>
      )}
    </div>
  );
}
