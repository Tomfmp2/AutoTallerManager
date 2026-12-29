import { useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { Button } from '../components/Button';
import { FormDialog } from '../components/Dialog';
import { Empty, Load } from '../components/Feedback';
import { SearchField, SelectField, TextField } from '../components/Field';
import { Page, Panel } from '../components/Page';
import { ConfirmDialog } from '../components/ReasonDialog';
import { Badge } from '../components/Status';
import { Pager, Table } from '../components/Table';
import { send, withQuery } from '../lib/api';
import { readForm } from '../lib/form';
import { money, number } from '../lib/format';
import { useSession } from '../lib/session';
import type { Option, Page as PageOf, Part } from '../lib/types';
import { useAction } from '../lib/useAction';
import { useApi } from '../lib/useApi';
import { useDebounced } from '../lib/useDebounced';

type Editing = { mode: 'new' } | { mode: 'edit' | 'delete'; part: Part };

export function Parts() {
  const { rol } = useSession();
  const [params, setParams] = useSearchParams();
  const onlyLow = params.has('bajo-minimo');
  const [search, setSearch] = useState('');
  const [pageNumber, setPageNumber] = useState(1);
  const [editing, setEditing] = useState<Editing>();
  const parts = useApi<PageOf<Part>>(
    withQuery('repuestos', { search: useDebounced(search.trim()), soloBajoMinimo: onlyLow, pageNumber, pageSize: 12 }), { keepPrevious: true });
  const close = () => {
    setEditing(undefined);
    parts.reload();
  };

  return (
    <Page title="Repuestos" actions={<Button onClick={() => setEditing({ mode: 'new' })}>Agregar repuesto</Button>}>
      <div className="mb-4 flex flex-wrap items-center gap-x-6 gap-y-3">
        <SearchField label="Buscar un repuesto" placeholder="Nombre o código" value={search} onSearch={(value) => {
          setPageNumber(1);
          setSearch(value);
        }} />
        <label className="flex min-h-10 items-center gap-2">
          <input type="checkbox" className="size-4 accent-action" checked={onlyLow} onChange={(event) => {
            setPageNumber(1);
            setParams(event.target.checked ? { 'bajo-minimo': '1' } : {});
          }} />
          Solo los que hay que pedir
        </label>
      </div>
      <Load resource={parts}>
        {(page) => page.items.length === 0 ? (
          <Panel><Empty title={onlyLow ? 'No hay que pedir ningún repuesto' : 'Ningún repuesto coincide'} /></Panel>
        ) : (
          <>
            <Table caption="Repuestos" rows={page.items} columns={[
              { name: 'Repuesto', cell: (row) => (
                <span><span className="font-medium">{row.descripcion}</span><span className="block text-sm text-steel">{[row.codigo, row.marca].filter(Boolean).join(', ')}</span></span>
              ) },
              { title: 'Categoría', cell: (row) => row.categoria },
              { title: 'Ubicación', cell: (row) => row.ubicacion ?? <span className="text-steel">Sin ubicación</span> },
              { title: 'Precio', align: 'right', cell: (row) => money(row.precioUnitario) },
              { title: 'Existencias', align: 'right', cell: (row) => (
                <span className="inline-flex flex-wrap items-center justify-end gap-2">
                  {row.bajoMinimo && <Badge tone={row.stockActual === 0 ? 'stop' : 'wait'}>{row.stockActual === 0 ? 'Agotado' : 'Pedir'}</Badge>}
                  <span>{number(row.stockActual)} <span className="text-steel">(mínimo {number(row.stockMinimo)})</span></span>
                </span>
              ) },
              { name: 'Acciones', align: 'right', cell: (row) => (
                <span className="flex justify-end">
                  <Button variant="quiet" aria-label={`Editar ${row.descripcion}`} onClick={() => setEditing({ mode: 'edit', part: row })}>Editar</Button>
                  {rol === 'Admin' && <Button variant="quiet" aria-label={`Eliminar ${row.descripcion}`} onClick={() => setEditing({ mode: 'delete', part: row })}>Eliminar</Button>}
                </span>
              ) },
            ]} />
            <Pager page={page} onPage={setPageNumber} />
          </>
        )}
      </Load>
      {editing && editing.mode !== 'delete' && <PartDialog part={editing.mode === 'edit' ? editing.part : undefined} onClose={close} />}
      {editing?.mode === 'delete' && (
        <ConfirmDialog title={`Eliminar ${editing.part.descripcion}`} submitText="Eliminar repuesto" done="Repuesto eliminado" onClose={close}
          text="Deja de aparecer en el inventario. Las facturas que ya lo usaron no cambian."
          onConfirm={() => send('DELETE', `repuestos/${editing.part.id}`)} />
      )}
    </Page>
  );
}

function PartDialog({ part, onClose }: { part?: Part; onClose: () => void }) {
  const { run, busy, error } = useAction();
  const categories = useApi<Option[]>('catalogos/categorias-repuesto');
  return (
    <FormDialog title={part ? 'Editar repuesto' : 'Agregar un repuesto'} submitText={part ? 'Guardar cambios' : 'Agregar repuesto'}
      busy={busy} error={error} onClose={onClose}
      onSubmit={async (event) => {
        const form = readForm(event);
        const stock = form.number('stock');
        const data = {
          partCategoryId: form.number('partCategoryId'),
          descripcion: form.text('descripcion'),
          marca: form.optional('marca'),
          ubicacion: form.optional('ubicacion'),
          precioUnitario: form.number('precioUnitario'),
          stockMinimo: form.number('stockMinimo'),
        };
        const saved = part
          ? await run(() => send('PUT', `repuestos/${part.id}`, { ...data, stockActual: stock }), 'Cambios guardados')
          : await run(() => send('POST', 'repuestos', { ...data, codigo: form.text('codigo'), stockInicial: stock }), 'Repuesto agregado');
        if (saved) onClose();
      }}>
      <Load resource={categories}>
        {(options) => (
          <div className="grid gap-4 sm:grid-cols-2">
            <TextField label="Nombre" name="descripcion" defaultValue={part?.descripcion} maxLength={200} className="sm:col-span-2" />
            {!part && <TextField label="Código" name="codigo" maxLength={50} placeholder="FRE-010" />}
            <SelectField label="Categoría" name="partCategoryId" defaultValue={part?.partCategoryId ?? ''}>
              <option value="">Elige la categoría</option>
              {options.map(({ id, nombre }) => <option key={id} value={id}>{nombre}</option>)}
            </SelectField>
            <TextField label="Marca" name="marca" required={false} defaultValue={part?.marca ?? ''} maxLength={100} />
            <TextField label="Ubicación" name="ubicacion" required={false} defaultValue={part?.ubicacion ?? ''} maxLength={50} placeholder="Estante B3" />
            <TextField label="Precio en pesos" name="precioUnitario" type="number" min={1} defaultValue={part?.precioUnitario} />
            <TextField label="Existencias" name="stock" type="number" min={0} defaultValue={part?.stockActual} />
            <TextField label="Mínimo" name="stockMinimo" type="number" min={0} defaultValue={part?.stockMinimo} hint="Al llegar a este número se marca para pedir." />
          </div>
        )}
      </Load>
    </FormDialog>
  );
}
