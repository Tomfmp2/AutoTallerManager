import { useState } from 'react';
import { Empty, Load } from '../components/Feedback';
import { SelectField, TextField } from '../components/Field';
import { Page, Panel } from '../components/Page';
import { Badge } from '../components/Status';
import { Pager } from '../components/Table';
import { withQuery } from '../lib/api';
import { dateTime } from '../lib/format';
import type { Tone } from '../lib/orders';
import type { Change, Page as PageOf } from '../lib/types';
import { useApi } from '../lib/useApi';
import { useDebounced } from '../lib/useDebounced';

const entities = [
  ['ServiceOrder', 'Órdenes'],
  ['Invoice', 'Facturas'],
  ['Part', 'Repuestos'],
  ['Vehicle', 'Vehículos'],
  ['Customer', 'Clientes'],
  ['User', 'Cuentas'],
] as const;

const actions: Record<Change['accion'], { label: string; tone: Tone }> = {
  CREATE: { label: 'Creó', tone: 'go' },
  UPDATE: { label: 'Cambió', tone: 'info' },
  DELETE: { label: 'Eliminó', tone: 'stop' },
};

export function Changes() {
  const [entity, setEntity] = useState('');
  const [recordId, setRecordId] = useState('');
  const [pageNumber, setPageNumber] = useState(1);
  const changes = useApi<PageOf<Change>>(
    withQuery('admin/cambios', { entidad: entity, registroId: useDebounced(recordId), pageNumber, pageSize: 15 }), { keepPrevious: true });

  return (
    <Page title="Historial de cambios" intro="Quién cambió cada dato, cuándo y qué decía antes.">
      <div className="mb-5 flex flex-wrap gap-4">
        <SelectField label="Qué se cambió" isFilter className="w-56" value={entity} onChange={(event) => {
          setPageNumber(1);
          setEntity(event.target.value);
        }}>
          <option value="">Todo</option>
          {entities.map(([id, label]) => <option key={id} value={id}>{label}</option>)}
        </SelectField>
        <TextField label="Número" type="number" min={1} isFilter className="w-40" value={recordId} onChange={(event) => {
          setPageNumber(1);
          setRecordId(event.target.value);
        }} />
      </div>
      <Load resource={changes}>
        {(page) => page.items.length === 0 ? <Panel><Empty title={entity || recordId ? 'No hay cambios con ese filtro' : 'Todavía no hay cambios'}>{!entity && !recordId && <p>Desde ahora, cada dato que alguien cree, cambie o elimine queda anotado aquí.</p>}</Empty></Panel> : (
          <>
            <ol className="divide-y divide-line rounded-panel border border-line bg-paper">
              {page.items.map((change) => <ChangeItem key={change.id} change={change} />)}
            </ol>
            <Pager page={page} onPage={setPageNumber} />
          </>
        )}
      </Load>
    </Page>
  );
}

function ChangeItem({ change }: { change: Change }) {
  const { label, tone } = actions[change.accion];
  const isUpdate = change.accion === 'UPDATE';
  return (
    <li className="grid gap-x-6 gap-y-2 px-4 py-4 sm:px-5 lg:grid-cols-[17rem_1fr]">
      <div>
        <p className="font-medium">{change.usuario ?? 'El programa'}</p>
        <p className="text-sm text-steel">{dateTime(change.fecha)}</p>
        <p className="mt-1"><Badge tone={tone}>{label}</Badge> {change.entidad} {change.registroId}</p>
      </div>
      <dl className="grid content-start gap-x-6 gap-y-1 sm:grid-cols-[10rem_1fr]">
        {change.campos.map(({ campo, antes, despues }) => (
          <div key={campo} className="contents">
            <dt className="text-steel">{campo}</dt>
            <dd className="min-w-0 break-words whitespace-pre-line">
              {isUpdate && <><span className="text-steel line-through decoration-1">{antes ?? 'vacío'}</span><span className="sr-only"> pasó a </span>{' '}</>}
              <span className={isUpdate ? 'font-medium' : ''}>{(change.accion === 'DELETE' ? antes : despues) ?? 'vacío'}</span>
            </dd>
          </div>
        ))}
      </dl>
    </li>
  );
}
