import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import Button from '../../components/atoms/Button';
import FormField from '../../components/molecules/FormField';
import ModalDialog from '../../components/organisms/ModalDialog';
import LegacyCrudSection from './LegacyCrudSection';
import { useHasPermission } from '../../hooks/usePermissions';
import {
  createSeForpla,
  deleteSeForpla,
  listSeForpla,
  updateSeForpla,
  type ActualizarSeForplaData,
  type SeForplaDto,
} from '../../lib/api/admin/adminCatalogosApi';

function getErrorMessage(error: unknown, fallback: string): string {
  if (error && typeof error === 'object') {
    const err = error as { userMessage?: string; message?: string };
    return err.userMessage || err.message || fallback;
  }
  return fallback;
}

function emptyToNull(value: string) {
  const trimmed = value.trim();
  return trimmed === '' ? null : trimmed;
}

function matchesSearch(search: string, values: Array<string | number | null | undefined>) {
  const q = search.trim().toLowerCase();
  if (!q) return true;
  return values.some((value) => String(value ?? '').toLowerCase().includes(q));
}

function parseOptionalNumber(value?: string | null) {
  if (value == null || value.trim() === '') return null;
  const parsed = Number(value);
  return Number.isNaN(parsed) ? null : parsed;
}

function getTemplateFileName(item: SeForplaDto) {
  const extension = item.extForm.startsWith('.') ? item.extForm.slice(1) : item.extForm;
  return `${item.nomForm}.${extension}`;
}

function getTemplatePdfUrl(codForm: string) {
  return `/api/admin/catalogos/plantillas/${encodeURIComponent(codForm)}/pdf`;
}

function getTemplateMimeType(extension: string) {
  const normalized = extension.toLowerCase().replace(/^\./, '');
  if (normalized === 'doc') return 'application/msword';
  if (normalized === 'docx') return 'application/vnd.openxmlformats-officedocument.wordprocessingml.document';
  return 'application/octet-stream';
}

function decodeBase64(base64: string) {
  const binary = atob(base64);
  const bytes = new Uint8Array(binary.length);
  for (let i = 0; i < binary.length; i += 1) bytes[i] = binary.charCodeAt(i);
  return bytes;
}

function openTemplatePdf(item: SeForplaDto) {
  window.open(getTemplatePdfUrl(item.codForm), '_blank', 'noopener,noreferrer');
}

function downloadTemplateFile(item: SeForplaDto) {
  const fileName = getTemplateFileName(item);
  const fileBytes = decodeBase64(item.blobForm);
  const mimeType = getTemplateMimeType(item.extForm);
  const url = URL.createObjectURL(new Blob([fileBytes], { type: mimeType }));

  const anchor = document.createElement('a');
  anchor.href = url;
  anchor.download = fileName;
  anchor.rel = 'noopener noreferrer';
  document.body.appendChild(anchor);
  anchor.click();
  anchor.remove();

  window.setTimeout(() => URL.revokeObjectURL(url), 1000);
}

function readFileAsBase64(file: File): Promise<string> {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onload = () => {
      const result = String(reader.result ?? '');
      resolve(result.includes(',') ? result.split(',')[1] : result);
    };
    reader.onerror = () => reject(reader.error ?? new Error('No se pudo leer el archivo.'));
    reader.readAsDataURL(file);
  });
}

const schema = z.object({
  codForm: z.string().min(1, 'El código es obligatorio').max(30, 'Máximo 30 caracteres'),
  usucod: z.string().min(1, 'El usuario es obligatorio').max(30, 'Máximo 30 caracteres'),
  tipoCod: z.string().optional(),
  nomForm: z.string().min(1, 'El nombre es obligatorio').max(200, 'Máximo 200 caracteres'),
  blobForm: z.string().min(1, 'El archivo Word es obligatorio'),
  sisForm: z.string().min(1, 'El sistema es obligatorio').max(100, 'Máximo 100 caracteres'),
  obsForm: z.string().max(500, 'Máximo 500 caracteres').optional(),
  extForm: z.string().min(1, 'La extensión es obligatoria').max(20, 'Máximo 20 caracteres'),
  alto: z.string().optional(),
  ancho: z.string().optional(),
});

type FormData = z.infer<typeof schema>;
type Mode = 'crear' | 'editar' | null;

export default function AdminPlantillasSection() {
  const canEdit = useHasPermission('admin.catalogos.editar');
  const qc = useQueryClient();
  const [modal, setModal] = useState<Mode>(null);
  const [selected, setSelected] = useState<SeForplaDto | null>(null);
  const [deleting, setDeleting] = useState<SeForplaDto | null>(null);
  const [blobFileName, setBlobFileName] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [status, setStatus] = useState<string | null>(null);
  const [search, setSearch] = useState('');

  const form = useForm<FormData>({ resolver: zodResolver(schema) as any });
  const { data, isLoading, isError } = useQuery({ queryKey: ['admin-catalogos', 'plantillas'], queryFn: listSeForpla });
  const filteredData = (data ?? []).filter((item) => matchesSearch(search, [item.codForm, item.usucod, item.tipoCod, item.nomForm, item.extForm]));

  const createMut = useMutation({
    mutationFn: createSeForpla,
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['admin-catalogos', 'plantillas'] }); setModal(null); setError(null); setStatus('Plantilla creada correctamente.'); },
    onError: (err) => setError(getErrorMessage(err, 'No se pudo crear la plantilla.')),
  });

  const updateMut = useMutation({
    mutationFn: ({ codForm, body }: { codForm: string; body: ActualizarSeForplaData }) => updateSeForpla(codForm, body),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['admin-catalogos', 'plantillas'] }); setModal(null); setError(null); setStatus('Plantilla actualizada correctamente.'); },
    onError: (err) => setError(getErrorMessage(err, 'No se pudo actualizar la plantilla.')),
  });

  const deleteMut = useMutation({
    mutationFn: (codForm: string) => deleteSeForpla(codForm),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['admin-catalogos', 'plantillas'] }); setDeleting(null); setError(null); setStatus('Plantilla eliminada correctamente.'); },
    onError: (err) => setError(getErrorMessage(err, 'No se pudo eliminar la plantilla.')),
  });

  function openCreate() {
    form.reset({ codForm: '', usucod: '', tipoCod: '', nomForm: '', blobForm: '', sisForm: '', obsForm: '', extForm: '', alto: '', ancho: '' });
    setBlobFileName('');
    setSelected(null);
    setError(null);
    setStatus(null);
    setModal('crear');
  }

  function openEdit(item: SeForplaDto) {
    form.reset({
      codForm: item.codForm,
      usucod: item.usucod,
      tipoCod: item.tipoCod == null ? '' : String(item.tipoCod),
      nomForm: item.nomForm,
      blobForm: item.blobForm,
      sisForm: item.sisForm,
      obsForm: item.obsForm ?? '',
      extForm: item.extForm,
      alto: item.alto == null ? '' : String(item.alto),
      ancho: item.ancho == null ? '' : String(item.ancho),
    });
    setBlobFileName('Archivo actual cargado');
    setSelected(item);
    setError(null);
    setStatus(null);
    setModal('editar');
  }

  function submit(values: FormData) {
    const body = {
      tipoCod: parseOptionalNumber(values.tipoCod),
      nomForm: values.nomForm,
      blobForm: values.blobForm,
      sisForm: values.sisForm,
      obsForm: emptyToNull(values.obsForm ?? ''),
      extForm: values.extForm,
      alto: parseOptionalNumber(values.alto),
      ancho: parseOptionalNumber(values.ancho),
    };

    if (modal === 'crear') createMut.mutate({ codForm: values.codForm, usucod: values.usucod, ...body });
    if (modal === 'editar' && selected) updateMut.mutate({ codForm: selected.codForm, body });
  }

  return (
    <div className="space-y-4">
      {status && <div className="rounded border border-green-200 bg-green-50 px-3 py-2 text-sm text-green-700">{status}</div>}
      <LegacyCrudSection
        title="Plantillas"
        description="Catálogo SEFORPLA. Se sube un archivo Word y se guarda automáticamente."
        items={filteredData}
        columns={[
          { header: 'Código', render: (item) => item.codForm },
          { header: 'Usuario', render: (item) => item.usucod },
          { header: 'Tipo', render: (item) => item.tipoCod ?? '—' },
          { header: 'Nombre', render: (item) => item.nomForm },
          { header: 'Ext.', render: (item) => item.extForm },
        ]}
        getRowKey={(item) => item.codForm}
        isLoading={isLoading}
        isError={isError}
        errorMessage="No se pudieron cargar las plantillas."
        emptyMessage="No hay plantillas cargadas."
        canEdit={canEdit}
        onCreate={openCreate}
        onEdit={openEdit}
        onDelete={(item) => setDeleting(item)}
        onView={openTemplatePdf}
        onDownload={downloadTemplateFile}
        actionLabel="Crear plantilla"
        searchValue={search}
        searchPlaceholder="Buscar plantillas..."
        onSearchChange={setSearch}
      />

      {modal && (
        <ModalDialog
          open
          title={modal === 'crear' ? 'Crear plantilla' : 'Editar plantilla'}
          onClose={() => setModal(null)}
          size="lg"
          footer={(
            <>
              <Button variant="secondary" onClick={() => setModal(null)}>Cancelar</Button>
              <Button type="submit" form="forpla-form" loading={createMut.isPending || updateMut.isPending}>Guardar</Button>
            </>
          )}
        >
          <form id="forpla-form" onSubmit={form.handleSubmit(submit)} className="grid gap-3 md:grid-cols-2">
            {error && <div className="md:col-span-2 rounded border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">{error}</div>}
            <FormField label="Código" error={form.formState.errors.codForm?.message}><input {...form.register('codForm')} disabled={modal === 'editar'} className="w-full rounded border border-gray-300 px-3 py-2 text-sm disabled:bg-gray-100" /></FormField>
            <FormField label="Usuario" error={form.formState.errors.usucod?.message}><input {...form.register('usucod')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" /></FormField>
            <FormField label="Tipo" error={form.formState.errors.tipoCod?.message}><input {...form.register('tipoCod')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" placeholder="Opcional" /></FormField>
            <FormField label="Nombre" error={form.formState.errors.nomForm?.message}><input {...form.register('nomForm')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" /></FormField>
            <FormField label="Archivo Word" error={form.formState.errors.blobForm?.message} className="md:col-span-2">
              <div className="space-y-2 rounded border border-gray-300 bg-gray-50 px-3 py-3">
                <input
                  type="file"
                  accept=".doc,.docx,application/msword,application/vnd.openxmlformats-officedocument.wordprocessingml.document"
                  onChange={async (e) => {
                    const file = e.target.files?.[0];
                    if (!file) return;
                    const base64 = await readFileAsBase64(file);
                    form.setValue('blobForm', base64, { shouldDirty: true, shouldValidate: true });
                    setBlobFileName(file.name);
                  }}
                  className="block w-full text-sm text-slate-700 file:mr-4 file:rounded-md file:border-0 file:bg-slate-900 file:px-3 file:py-2 file:text-sm file:font-medium file:text-white hover:file:bg-slate-700"
                />
                <div className="text-xs text-slate-500">Suba un archivo Word (.doc o .docx).</div>
                <div className="text-xs font-medium text-slate-600">{blobFileName || 'Sin archivo seleccionado'}</div>
              </div>
            </FormField>
            <FormField label="Sistema" error={form.formState.errors.sisForm?.message}><input {...form.register('sisForm')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" /></FormField>
            <FormField label="Observación" error={form.formState.errors.obsForm?.message}><input {...form.register('obsForm')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" /></FormField>
            <FormField label="Extensión" error={form.formState.errors.extForm?.message}><input {...form.register('extForm')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" /></FormField>
            <FormField label="Alto" error={form.formState.errors.alto?.message}><input {...form.register('alto')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" /></FormField>
            <FormField label="Ancho" error={form.formState.errors.ancho?.message}><input {...form.register('ancho')} className="w-full rounded border border-gray-300 px-3 py-2 text-sm" /></FormField>
          </form>
        </ModalDialog>
      )}

      {deleting && (
        <ModalDialog
          open
          title="Eliminar plantilla"
          onClose={() => setDeleting(null)}
          footer={(
            <>
              <Button variant="secondary" onClick={() => setDeleting(null)}>Cancelar</Button>
              <Button variant="danger" loading={deleteMut.isPending} onClick={() => deleteMut.mutate(deleting.codForm)}>Eliminar plantilla</Button>
            </>
          )}
        >
          <p className="text-sm text-gray-600">Está por eliminarse la plantilla <strong>{deleting.nomForm}</strong>.</p>
        </ModalDialog>
      )}
    </div>
  );
}
