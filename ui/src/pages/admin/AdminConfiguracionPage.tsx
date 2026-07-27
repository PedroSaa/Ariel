import { useState, useEffect, useMemo } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  getConfiguraciones,
  upsertConfiguracion,
  type ConfiguracionDto,
} from '../../lib/api/admin/adminConfiguracionApi';
import Spinner from '../../components/atoms/Spinner';
import IconButton from '../../components/atoms/IconButton';
import ModalDialog from '../../components/organisms/ModalDialog';
import Button from '../../components/atoms/Button';
import Toggle from '../../components/atoms/Toggle';
import TabPanel from '../../components/organisms/TabPanel';
import { useHasPermission } from '../../hooks/usePermissions';
import { PERMISSIONS } from '../../lib/generated/permissionCatalog';
import {
  getSecurityMeta,
  isSecurityConfigurationKey,
  isSecurityToggleKey,
  getRangeLabel,
} from './adminConfiguracionMeta';

type ModalMode = 'crear' | 'editar' | null;

function getErrorMessage(error: unknown, fallback: string): string {
  if (error && typeof error === 'object') {
    const err = error as { userMessage?: string; message?: string };
    return err.userMessage || err.message || fallback;
  }

  return fallback;
}

function isSecurityConfiguration(item: ConfiguracionDto): boolean {
  return item.grupo === 'seguridad' || isSecurityConfigurationKey(item.clave);
}

function inferInputType(clave: string, valor: string): 'text' | 'url' | 'number' {
  const lowerClave = clave.toLowerCase();
  if (lowerClave.includes('url') || valor.startsWith('http://') || valor.startsWith('https://')) return 'url';
  if (/^-?\d+(\.\d+)?$/.test(valor)) return 'number';
  return 'text';
}

// ── Security card — one per security entry ───────────────────────────────────

interface SecurityCardProps {
  item: ConfiguracionDto;
  draft: string;
  error?: string | null;
  onDraftChange: (item: ConfiguracionDto, valor: string) => void;
  saving?: boolean;
  disabled?: boolean;
}

function validateSecurityDraft(item: ConfiguracionDto, draft: string): string | null {
  const meta = getSecurityMeta(item.clave);
  const inputType = meta?.inputType ?? (isSecurityToggleKey(item.clave) ? 'toggle' : 'text');
  const minValue = meta?.minValue ?? item.minValue ?? null;
  const maxValue = item.maxValue ?? null;

  if (inputType === 'toggle') {
    return draft === 'true' || draft === 'false' ? null : 'Ingresa un valor booleano válido.';
  }
  const parsed = Number(draft);
  if (!Number.isFinite(parsed)) return 'Ingresa un número válido.';
  if (minValue != null && parsed < minValue) return `El valor mínimo es ${minValue}.`;
  if (maxValue != null && parsed > maxValue) return `El valor máximo es ${maxValue}.`;
  return null;
}

function SecurityCard({ item, draft, error, onDraftChange, saving, disabled }: SecurityCardProps) {
  const meta = getSecurityMeta(item.clave);
  const label = meta?.label ?? item.clave;
  const helpText = meta?.helpText ?? item.descripcion;
  const inputType = meta?.inputType ?? (isSecurityToggleKey(item.clave) ? 'toggle' : 'text');
  const minValue = meta?.minValue ?? item.minValue ?? null;
  const maxValue = item.maxValue ?? null;
  const toggleId = `security-toggle-${item.clave.replace(/[^a-zA-Z0-9_-]/g, '-')}`;

  return (
    <div className="rounded-lg border border-gray-200 bg-white px-4 py-3.5 shadow-sm transition-shadow hover:shadow-md">
      <div className="mb-1 flex items-start justify-between gap-3">
        <div className="min-w-0 flex-1">
          <span className="block text-sm font-medium text-gray-800">{label}</span>
          <span className="mt-0.5 block text-xs leading-relaxed text-gray-500">{helpText}</span>
        </div>
      </div>

      <div className="mt-2 space-y-2">
        {inputType === 'toggle' && (
          <div className="flex items-center justify-between gap-3 rounded border border-gray-300 px-3 py-2.5 text-sm text-gray-700">
            <label htmlFor={toggleId} className="cursor-pointer select-none">
              {draft === 'true' ? 'Activado' : draft === 'false' ? 'Desactivado' : draft}
            </label>
            <Toggle
              id={toggleId}
              checked={draft === 'true'}
              onChange={(e) => onDraftChange(item, e.target.checked ? 'true' : 'false')}
              label=""
              disabled={saving || disabled}
            />
          </div>
        )}

        {inputType === 'number' && (
          <div className="flex items-center gap-2">
            <input
              type="number"
              value={draft}
              min={minValue ?? undefined}
              max={maxValue ?? undefined}
              disabled={saving || disabled}
              onChange={(e) => onDraftChange(item, e.target.value)}
              className="block w-24 rounded border border-gray-300 px-2.5 py-1.5 text-sm text-gray-900 transition-colors focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/20 disabled:cursor-not-allowed disabled:opacity-50"
            />
            {meta?.unit && <span className="text-sm text-gray-500">{meta.unit}</span>}
          </div>
        )}

        {inputType === 'text' && <span className="text-sm text-gray-700">{item.valor}</span>}

        {error && <p className="text-xs text-red-600">{error}</p>}
      </div>

      {/* Human-readable range hint */}
      {minValue != null && maxValue != null && meta?.unit && (
        <p className="mt-1.5 text-xs text-gray-400">
          {getRangeLabel(minValue, maxValue, meta.unit)}
        </p>
      )}
      {/* Fallback range for entries without metadata unit */}
      {minValue != null && maxValue != null && !meta?.unit && (
        <p className="mt-1.5 text-xs text-gray-400">
          {getRangeLabel(minValue, maxValue)}
        </p>
      )}

    </div>
  );
}

interface ConfigCardProps {
  title: string;
  description?: string | null;
  value: string;
  rangeLabel?: string;
  updatedAt?: string;
  canEdit?: boolean;
  onEdit: () => void;
}

function ConfigCard({ title, description, value, rangeLabel, updatedAt, canEdit, onEdit }: ConfigCardProps) {
  return (
    <div className="rounded-lg border border-gray-200 bg-white px-4 py-3.5 shadow-sm transition-shadow hover:shadow-md">
      <div className="flex items-start justify-between gap-3">
        <div className="min-w-0 flex-1">
          <span className="block text-sm font-medium text-gray-800">{title}</span>
          {description && <span className="mt-0.5 block text-xs leading-relaxed text-gray-500">{description}</span>}
        </div>
        {canEdit && <IconButton name="edit" tooltip="Editar" onClick={onEdit} />}
      </div>

      <div className="mt-3 space-y-1">
        <div className="text-sm text-gray-700">{value || '—'}</div>
        {rangeLabel && <p className="text-xs text-gray-400">{rangeLabel}</p>}
        {updatedAt && <p className="text-xs text-gray-400">Actualizado: {new Date(updatedAt).toLocaleDateString()}</p>}
      </div>
    </div>
  );
}

// ── Page ─────────────────────────────────────────────────────────────────────

export default function AdminConfiguracionPage() {
  const qc = useQueryClient();
  const canEditConfiguracion = useHasPermission(PERMISSIONS.ADMIN_CONFIG_EDITAR);
  const [modal, setModal] = useState<ModalMode>(null);
  const [editing, setEditing] = useState<ConfiguracionDto | null>(null);
  const [formData, setFormData] = useState({ clave: '', valor: '', descripcion: '' });
  const [formError, setFormError] = useState<string | null>(null);
  const [actionMessage, setActionMessage] = useState<string | null>(null);
  const [activeTab, setActiveTab] = useState<'seguridad' | 'general'>('seguridad');
  const [securityDrafts, setSecurityDrafts] = useState<Record<string, string>>({});
  const [securityNotice, setSecurityNotice] = useState<string | null>(null);

  const { data, isLoading, isError } = useQuery({
    queryKey: ['admin-configuracion'],
    queryFn: getConfiguraciones,
  });

  const upsertMut = useMutation({
    mutationFn: async (items: Array<{ item: ConfiguracionDto; valor: string }>) => Promise.all(
      items.map(({ item, valor }) => upsertConfiguracion({ clave: item.clave, valor, descripcion: item.descripcion })),
    ),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin-configuracion'] });
      setEditing(null);
      setModal(null);
      setFormError(null);
      setSecurityNotice(null);
      setActionMessage('Configuración guardada correctamente.');
    },
    onError: (error) => setFormError(getErrorMessage(error, 'No se pudo guardar la configuración.')),
  });

  function openCreate() {
    if (!canEditConfiguracion) return;
    setEditing(null);
    setFormData({ clave: '', valor: '', descripcion: '' });
    setFormError(null);
    setActionMessage(null);
    setModal('crear');
  }

  function startEdit(item: ConfiguracionDto) {
    if (!canEditConfiguracion) return;
    setEditing(item);
    setFormData({
      clave: item.clave,
      valor: item.valor,
      descripcion: item.descripcion ?? '',
    });
    setFormError(null);
    setActionMessage(null);
    setModal('editar');
  }

  function closeModal() {
    setEditing(null);
    setModal(null);
    setFormError(null);
  }

  function saveEdit() {
    if (!canEditConfiguracion) return;
    if (!formData.clave.trim()) {
      setFormError('La clave es obligatoria.');
      return;
    }

    if (!formData.valor.trim()) {
      setFormError('El valor es obligatorio.');
      return;
    }

    setFormError(null);
    const item: ConfiguracionDto = {
      id: editing?.id ?? '00000000-0000-0000-0000-000000000000',
      clave: formData.clave.trim(),
      valor: formData.valor.trim(),
      descripcion: formData.descripcion.trim(),
      actualizadoEn: editing?.actualizadoEn ?? new Date().toISOString(),
    };
    upsertMut.mutate([{ item, valor: item.valor }]);
  }

  useEffect(() => {
    if (!data) return;

    const nextDrafts: Record<string, string> = {};
    for (const item of data.filter(isSecurityConfiguration)) {
      nextDrafts[item.clave] = item.valor;
    }

    setSecurityDrafts(nextDrafts);
    setSecurityNotice(null);
  }, [data]);

  // ── Group data ──────────────────────────────────────────────────────────

  const securityEntries: ConfiguracionDto[] = [];
  const generalEntries: ConfiguracionDto[] = [];

  if (data) {
    for (const item of data) {
      if (isSecurityConfiguration(item)) {
        securityEntries.push(item);
      } else {
        generalEntries.push(item);
      }
    }
  }

  // Sort security entries by metadata displayOrder (known keys first), then by clave
  securityEntries.sort((a, b) => {
    const metaA = getSecurityMeta(a.clave);
    const metaB = getSecurityMeta(b.clave);
    const orderA = metaA?.displayOrder ?? 999;
    const orderB = metaB?.displayOrder ?? 999;
    if (orderA !== orderB) return orderA - orderB;
    return a.clave.localeCompare(b.clave);
  });

  const securityErrors = useMemo(() => {
    const next: Record<string, string | null> = {};
    for (const item of securityEntries) {
      const draft = securityDrafts[item.clave] ?? item.valor;
      next[item.clave] = validateSecurityDraft(item, draft);
    }
    return next;
  }, [securityDrafts, securityEntries]);

  const hasSecurityChanges = securityEntries.some((item) => (securityDrafts[item.clave] ?? item.valor) !== item.valor);
  function saveAllSecurityChanges() {
    if (!canEditConfiguracion) return;
    if (securityEntries.length === 0) return;

    const invalidLabels = securityEntries
      .filter((item) => securityErrors[item.clave])
      .map((item) => getSecurityMeta(item.clave)?.label ?? item.clave);

    if (invalidLabels.length > 0) {
      setSecurityNotice(`Corrige estos campos antes de guardar: ${invalidLabels.join(', ')}.`);
      return;
    }

    const changes = securityEntries
      .filter((item) => (securityDrafts[item.clave] ?? item.valor) !== item.valor)
      .map((item) => ({ item, valor: securityDrafts[item.clave] ?? item.valor }));

    if (changes.length === 0) {
      setSecurityNotice('No hay cambios para guardar.');
      return;
    }

    setFormError(null);
    setSecurityNotice(null);
    upsertMut.mutate(changes);
  }

  const tabs = useMemo(() => ([
    {
      id: 'seguridad',
      label: 'Seguridad',
      content: (
        <section>
          <p className="mb-4 text-sm text-gray-500">
            Configura las políticas de seguridad del sistema. Guarda los cambios desde el botón superior.
          </p>

          {securityNotice && (
            <div className="mb-4 rounded border border-amber-200 bg-amber-50 px-3 py-2 text-sm text-amber-800">
              {securityNotice}
            </div>
          )}

          {formError && (
            <div className="mb-4 rounded border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">
              {formError}
            </div>
          )}

          {securityEntries.length > 0 ? (
            <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
              {securityEntries.map((item) => (
                <SecurityCard
                  key={item.id}
                  item={item}
                  draft={securityDrafts[item.clave] ?? item.valor}
                  error={securityErrors[item.clave]}
                  onDraftChange={(changedItem, value) => {
                    setSecurityDrafts((prev) => ({ ...prev, [changedItem.clave]: value }));
                    setSecurityNotice(null);
                  }}
                  saving={upsertMut.isPending}
                  disabled={!canEditConfiguracion}
                />
              ))}
            </div>
          ) : (
            <p className="py-8 text-center text-sm text-gray-500">No hay configuraciones de seguridad registradas todavía.</p>
          )}
        </section>
      ),
    },
    {
      id: 'general',
      label: 'General',
      content: (
        <section>
          <p className="mb-4 text-sm text-gray-500">
            Parámetros generales del sistema. Edita las tarjetas para mantener una lectura más clara.
          </p>

          {generalEntries.length > 0 ? (
            <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
              {generalEntries.map((item) => {
                const rangeLabel = item.minValue != null && item.maxValue != null
                  ? getRangeLabel(item.minValue, item.maxValue)
                  : undefined;

                return (
                  <ConfigCard
                    key={item.id}
                    title={item.clave}
                    description={item.descripcion}
                    value={item.valor}
                    rangeLabel={rangeLabel}
                    updatedAt={item.actualizadoEn}
                    canEdit={canEditConfiguracion}
                    onEdit={() => startEdit(item)}
                  />
                );
              })}
            </div>
          ) : (
            <p className="py-8 text-center text-sm text-gray-500">No hay configuraciones generales registradas todavía.</p>
          )}
        </section>
      ),
    },
  ]), [canEditConfiguracion, formError, generalEntries, securityDrafts, securityEntries, securityErrors, securityNotice, upsertMut.isPending]);

  useEffect(() => {
    if (activeTab === 'seguridad' && securityEntries.length === 0 && generalEntries.length > 0) {
      setActiveTab('general');
    }
    if (activeTab === 'general' && generalEntries.length === 0 && securityEntries.length > 0) {
      setActiveTab('seguridad');
    }
  }, [activeTab, generalEntries.length, securityEntries.length]);

  return (
    <div>
      {/* ── Header ──────────────────────────────────────────────────────── */}
      <div className="mb-6 flex items-center justify-between gap-3">
        <h2 className="text-lg font-semibold text-gray-800">Configuración del Sistema</h2>
        <div className="flex items-center gap-3">
          {actionMessage && (
            <span className="rounded border border-green-200 bg-green-50 px-3 py-1.5 text-sm text-green-700">
              {actionMessage}
            </span>
          )}
          {canEditConfiguracion && (
            <Button variant="secondary" onClick={openCreate}>
              Nueva configuración
            </Button>
          )}
          {canEditConfiguracion && (
            <Button onClick={saveAllSecurityChanges} loading={upsertMut.isPending} disabled={!hasSecurityChanges}>
              Guardar cambios
            </Button>
          )}
        </div>
      </div>

      {/* ── Loading ─────────────────────────────────────────────────────── */}
      {isLoading && (
        <div className="flex justify-center py-12"><Spinner size="lg" /></div>
      )}

      {/* ── Error ───────────────────────────────────────────────────────── */}
      {isError && (
        <p className="text-red-600 text-sm">No se pudo cargar la configuración.</p>
      )}

      {/* ── Content ─────────────────────────────────────────────────────── */}
      {data && (
        <div className="space-y-8">
          <TabPanel
            tabs={tabs}
            activeTab={activeTab}
            onTabChange={(tabId) => setActiveTab(tabId as 'seguridad' | 'general')}
          />

          {securityEntries.length === 0 && generalEntries.length === 0 && (
            <p className="py-8 text-center text-sm text-gray-500">
              No hay configuraciones registradas todavía.
            </p>
          )}
        </div>
      )}

      {/* ── Modal (general create/edit only) ──────────────────────────────── */}
        <ModalDialog
        open={modal !== null && canEditConfiguracion}
        title={modal === 'crear' ? 'Nueva configuración' : 'Editar configuración'}
        onClose={closeModal}
        footer={(
          <>
            <Button variant="secondary" onClick={closeModal}>Cancelar</Button>
            <Button onClick={saveEdit} loading={upsertMut.isPending}>Guardar</Button>
          </>
        )}
      >
        {formError && (
          <div className="mb-4 rounded border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">
            {formError}
          </div>
        )}

        <div className="space-y-3">
          <div>
            <label className="mb-1 block text-xs text-gray-600">Clave</label>
            <input
              type="text"
              value={formData.clave}
              onChange={(e) => setFormData((f) => ({ ...f, clave: e.target.value }))}
              disabled={modal === 'editar'}
              className="w-full rounded border border-gray-300 px-3 py-2 text-sm disabled:bg-gray-50 disabled:text-gray-500"
              placeholder="ej: auth.session.timeout"
            />
          </div>

          <div>
            <label className="mb-1 block text-xs text-gray-600">Valor</label>
            <input
              type={inferInputType(formData.clave, formData.valor)}
              value={formData.valor}
              onChange={(e) => setFormData((f) => ({ ...f, valor: e.target.value }))}
              className="w-full rounded border border-gray-300 px-3 py-2 text-sm"
              placeholder="Valor de configuración"
            />
          </div>

          <div>
            <label className="mb-1 block text-xs text-gray-600">Descripción</label>
            <textarea
              value={formData.descripcion}
              onChange={(e) => setFormData((f) => ({ ...f, descripcion: e.target.value }))}
              className="min-h-24 w-full rounded border border-gray-300 px-3 py-2 text-sm"
              placeholder="Contexto para el equipo sobre cuándo y por qué se usa esta configuración"
            />
          </div>
        </div>
      </ModalDialog>
    </div>
  );
}
