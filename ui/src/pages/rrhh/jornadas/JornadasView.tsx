import { useState } from 'react';
import type {
  JornadaResumenDto,
  JornadaDto,
  PaginatedRrhhResponse,
  DiaSemana,
  ActualizarJornadaBloqueRequest,
} from '../../../types/rrhh';
import { DIA_SEMANA_LABELS } from '../../../types/rrhh';

// ─── Types ───────────────────────────────────────────────────────────────────

interface JornadasViewProps {
  data: PaginatedRrhhResponse<JornadaResumenDto> | undefined;
  isLoading: boolean;
  page: number;
  onPageChange: (page: number) => void;
  selectedJornada: JornadaDto | undefined;
  isLoadingJornada: boolean;
  onEditClick: (id: string) => void;
  onToggleEstado: (id: string, activa: boolean) => void;
  onCreateSubmit: (nombre: string, descripcion: string, toleranciaAtrasoMinutos: number) => void;
  onUpdateSubmit: (id: string, nombre: string, descripcion: string, toleranciaAtrasoMinutos: number, bloques: ActualizarJornadaBloqueRequest[]) => void;
  isCreating: boolean;
  isUpdating: boolean;
}

// ─── Main view ───────────────────────────────────────────────────────────────

export function JornadasView({
  data,
  isLoading,
  page,
  onPageChange,
  selectedJornada,
  isLoadingJornada,
  onEditClick,
  onToggleEstado,
  onCreateSubmit,
  onUpdateSubmit,
  isCreating,
  isUpdating,
}: JornadasViewProps) {
  const [showCreateForm, setShowCreateForm] = useState(false);
  const [editId, setEditId] = useState<string | null>(null);

  function handleEditClick(id: string) {
    setEditId(id);
    onEditClick(id);
  }

  function handleCloseEdit() {
    setEditId(null);
  }

  if (isLoading) {
    return (
      <div className="flex items-center justify-center py-12 text-sm text-text-base/55">
        Cargando jornadas...
      </div>
    );
  }

  const items = data?.items ?? [];

  return (
    <section className="space-y-4">
      <div className="flex items-start justify-between">
        <div>
          <p className="text-xs font-semibold uppercase tracking-[0.2em] text-primary-700">RRHH</p>
          <h3 className="mt-2 text-xl font-semibold text-text-base">Jornadas Laborales</h3>
          <p className="mt-1 text-sm text-text-base/65">
            Configuración de plantillas de jornada laboral. Definí horarios y bloques semanales.
          </p>
        </div>
        <button
          onClick={() => setShowCreateForm(true)}
          className="rounded-lg bg-primary-600 px-4 py-2 text-sm font-medium text-white hover:bg-primary-700"
        >
          Nueva jornada
        </button>
      </div>

      {showCreateForm && (
        <CreateJornadaForm
          isCreating={isCreating}
          onSubmit={(nombre, descripcion, tolerancia) => {
            onCreateSubmit(nombre, descripcion, tolerancia);
            setShowCreateForm(false);
          }}
          onCancel={() => setShowCreateForm(false)}
        />
      )}

      {editId && (
        <EditJornadaModal
          jornada={selectedJornada}
          isLoading={isLoadingJornada}
          isUpdating={isUpdating}
          onSubmit={(nombre, descripcion, tolerancia, bloques) => {
            onUpdateSubmit(editId, nombre, descripcion, tolerancia, bloques);
            handleCloseEdit();
          }}
          onClose={handleCloseEdit}
        />
      )}

      {items.length === 0 ? (
        <div className="rounded-2xl border border-dashed border-border-base bg-surface-secondary p-6 text-center text-sm text-text-base/55">
          No hay jornadas registradas todavía.
        </div>
      ) : (
        <div className="overflow-hidden rounded-xl border border-border-base bg-surface">
          <table className="w-full text-sm">
            <thead className="bg-surface-secondary text-left text-xs font-semibold uppercase tracking-wide text-text-base/55">
              <tr>
                <th className="px-4 py-3">Nombre</th>
                <th className="px-4 py-3">Horas/sem</th>
                <th className="px-4 py-3">Bloques</th>
                <th className="px-4 py-3">Tolerancia</th>
                <th className="px-4 py-3">Estado</th>
                <th className="px-4 py-3">Acciones</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-border-base">
              {items.map((j) => (
                <tr key={j.id} className="hover:bg-surface-secondary">
                  <td className="px-4 py-3 font-medium text-text-base">{j.nombre}</td>
                  <td className="px-4 py-3 text-text-base/65">{j.horasSemanalesTeoricas} hrs/sem</td>
                  <td className="px-4 py-3 text-text-base/65">{j.cantidadBloques} bloques</td>
                  <td className="px-4 py-3 text-text-base/65">{j.toleranciaAtrasoMinutos} min</td>
                  <td className="px-4 py-3">
                    <EstadoBadge activa={j.activa} />
                  </td>
                  <td className="px-4 py-3">
                    <div className="flex gap-2">
                      <button
                        onClick={() => handleEditClick(j.id)}
                        className="rounded-lg border border-border-base px-3 py-1.5 text-xs hover:bg-surface-secondary"
                      >
                        Editar
                      </button>
                      <button
                        onClick={() => onToggleEstado(j.id, !j.activa)}
                        className="rounded-lg border border-border-base px-3 py-1.5 text-xs hover:bg-surface-secondary"
                      >
                        {j.activa ? 'Desactivar' : 'Activar'}
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {data && data.totalPaginas > 1 && (
        <div className="flex items-center justify-between text-sm text-text-base/65">
          <span>
            Página {page} de {data.totalPaginas} ({data.totalItems} registros)
          </span>
          <div className="flex gap-2">
            <button
              disabled={page <= 1}
              onClick={() => onPageChange(page - 1)}
              className="rounded-lg border border-border-base px-3 py-1.5 hover:bg-surface-secondary disabled:opacity-40"
            >
              Anterior
            </button>
            <button
              disabled={page >= data.totalPaginas}
              onClick={() => onPageChange(page + 1)}
              className="rounded-lg border border-border-base px-3 py-1.5 hover:bg-surface-secondary disabled:opacity-40"
            >
              Siguiente
            </button>
          </div>
        </div>
      )}
    </section>
  );
}

// ─── EstadoBadge ─────────────────────────────────────────────────────────────

function EstadoBadge({ activa }: { activa: boolean }) {
  if (activa) {
    return (
      <span className="inline-flex items-center rounded-full bg-green-100 px-2.5 py-0.5 text-xs font-medium text-green-700">
        Activa
      </span>
    );
  }
  return (
    <span className="inline-flex items-center rounded-full bg-surface-secondary px-2.5 py-0.5 text-xs font-medium text-text-base/55">
      Inactiva
    </span>
  );
}

// ─── CreateJornadaForm ────────────────────────────────────────────────────────

interface CreateJornadaFormProps {
  isCreating: boolean;
  onSubmit: (nombre: string, descripcion: string, toleranciaAtrasoMinutos: number) => void;
  onCancel: () => void;
}

function CreateJornadaForm({ isCreating, onSubmit, onCancel }: CreateJornadaFormProps) {
  const [nombre, setNombre] = useState('');
  const [descripcion, setDescripcion] = useState('');
  const [tolerancia, setTolerancia] = useState('10');

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    onSubmit(nombre, descripcion, Number(tolerancia));
  }

  return (
    <div className="rounded-xl border border-border-base bg-surface p-5 shadow-sm">
      <h4 className="mb-4 font-semibold text-text-base">Nueva jornada</h4>
      <form onSubmit={handleSubmit} className="space-y-4">
        <div className="space-y-1">
          <label htmlFor="jornada-nombre" className="text-sm font-medium text-text-base">
            Nombre
          </label>
          <input
            id="jornada-nombre"
            type="text"
            value={nombre}
            onChange={(e) => setNombre(e.target.value)}
            required
            className="w-full rounded-lg border border-border-base bg-surface px-3 py-2 text-sm outline-none focus:border-primary-500"
          />
        </div>
        <div className="space-y-1">
          <label htmlFor="jornada-descripcion" className="text-sm font-medium text-text-base">
            Descripción (opcional)
          </label>
          <textarea
            id="jornada-descripcion"
            value={descripcion}
            onChange={(e) => setDescripcion(e.target.value)}
            rows={2}
            className="w-full rounded-lg border border-border-base bg-surface px-3 py-2 text-sm outline-none focus:border-primary-500"
          />
        </div>
        <div className="space-y-1">
          <label htmlFor="jornada-tolerancia" className="text-sm font-medium text-text-base">
            Tolerancia atraso (minutos)
          </label>
          <input
            id="jornada-tolerancia"
            type="number"
            min={0}
            value={tolerancia}
            onChange={(e) => setTolerancia(e.target.value)}
            required
            className="w-full rounded-lg border border-border-base bg-surface px-3 py-2 text-sm outline-none focus:border-primary-500"
          />
        </div>
        <div className="flex gap-2">
          <button
            type="submit"
            disabled={isCreating}
            className="rounded-lg bg-primary-600 px-4 py-2 text-sm font-medium text-white hover:bg-primary-700 disabled:opacity-50"
          >
            {isCreating ? 'Guardando...' : 'Crear jornada'}
          </button>
          <button
            type="button"
            onClick={onCancel}
            className="rounded-lg border border-border-base px-4 py-2 text-sm hover:bg-surface-secondary"
          >
            Cancelar
          </button>
        </div>
      </form>
    </div>
  );
}

// ─── EditJornadaModal ─────────────────────────────────────────────────────────

interface EditJornadaModalProps {
  jornada: JornadaDto | undefined;
  isLoading: boolean;
  isUpdating: boolean;
  onSubmit: (nombre: string, descripcion: string, toleranciaAtrasoMinutos: number, bloques: ActualizarJornadaBloqueRequest[]) => void;
  onClose: () => void;
}

const DIAS_ORDERED: DiaSemana[] = [
  'Lunes',
  'Martes',
  'Miercoles',
  'Jueves',
  'Viernes',
  'Sabado',
  'Domingo',
];

interface BloqueRow {
  diaSemana: DiaSemana;
  horaInicio: string;
  horaFin: string;
  minutosColacion: string;
  enabled: boolean;
}

function buildDefaultRows(jornada: JornadaDto | undefined): BloqueRow[] {
  return DIAS_ORDERED.map((dia) => {
    const existing = jornada?.bloques.find((b) => b.diaSemana === dia);
    return {
      diaSemana: dia,
      horaInicio: existing?.horaInicio ?? '08:00',
      horaFin: existing?.horaFin ?? '17:00',
      minutosColacion: String(existing?.minutosColacion ?? 60),
      enabled: !!existing,
    };
  });
}

function EditJornadaModal({ jornada, isLoading, isUpdating, onSubmit, onClose }: EditJornadaModalProps) {
  const [nombre, setNombre] = useState(jornada?.nombre ?? '');
  const [descripcion, setDescripcion] = useState(jornada?.descripcion ?? '');
  const [tolerancia, setTolerancia] = useState(String(jornada?.toleranciaAtrasoMinutos ?? 10));
  const [rows, setRows] = useState<BloqueRow[]>(() => buildDefaultRows(jornada));

  // Re-initialize when jornada loads for the first time
  const [initializedId, setInitializedId] = useState<string | undefined>(jornada?.id);
  if (jornada && jornada.id !== initializedId) {
    setInitializedId(jornada.id);
    setNombre(jornada.nombre);
    setDescripcion(jornada.descripcion ?? '');
    setTolerancia(String(jornada.toleranciaAtrasoMinutos));
    setRows(buildDefaultRows(jornada));
  }

  function updateRow(dia: DiaSemana, field: keyof Omit<BloqueRow, 'diaSemana'>, value: string | boolean) {
    setRows((prev) =>
      prev.map((r) => (r.diaSemana === dia ? { ...r, [field]: value } : r)),
    );
  }

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    const bloques: ActualizarJornadaBloqueRequest[] = rows
      .filter((r) => r.enabled)
      .map((r) => ({
        diaSemana: r.diaSemana,
        horaInicio: r.horaInicio,
        horaFin: r.horaFin,
        minutosColacion: Number(r.minutosColacion),
      }));
    onSubmit(nombre, descripcion, Number(tolerancia), bloques);
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40" role="dialog" aria-modal="true">
      <div className="max-h-[90vh] w-full max-w-2xl overflow-y-auto rounded-2xl bg-surface p-6 shadow-xl">
        <div className="mb-4 flex items-center justify-between">
          <h4 className="text-lg font-semibold text-text-base">Editar jornada</h4>
          <button
            onClick={onClose}
            className="rounded-lg px-2 py-1 text-sm text-text-base/55 hover:bg-surface-secondary"
            aria-label="Cerrar"
          >
            ✕
          </button>
        </div>

        {isLoading ? (
          <div className="py-8 text-center text-sm text-text-base/55">Cargando datos de la jornada...</div>
        ) : (
          <form onSubmit={handleSubmit} className="space-y-5">
            <div className="space-y-1">
              <label htmlFor="edit-nombre" className="text-sm font-medium text-text-base">
                Nombre
              </label>
              <input
                id="edit-nombre"
                type="text"
                value={nombre}
                onChange={(e) => setNombre(e.target.value)}
                required
                className="w-full rounded-lg border border-border-base bg-surface px-3 py-2 text-sm outline-none focus:border-primary-500"
              />
            </div>
            <div className="space-y-1">
              <label htmlFor="edit-descripcion" className="text-sm font-medium text-text-base">
                Descripción (opcional)
              </label>
              <textarea
                id="edit-descripcion"
                value={descripcion}
                onChange={(e) => setDescripcion(e.target.value)}
                rows={2}
                className="w-full rounded-lg border border-border-base bg-surface px-3 py-2 text-sm outline-none focus:border-primary-500"
              />
            </div>
            <div className="space-y-1">
              <label htmlFor="edit-tolerancia" className="text-sm font-medium text-text-base">
                Tolerancia atraso (minutos)
              </label>
              <input
                id="edit-tolerancia"
                type="number"
                min={0}
                value={tolerancia}
                onChange={(e) => setTolerancia(e.target.value)}
                required
                className="w-full rounded-lg border border-border-base bg-surface px-3 py-2 text-sm outline-none focus:border-primary-500"
              />
            </div>

            <div>
              <h5 className="mb-3 text-sm font-semibold text-text-base">Bloques de horario</h5>
              <div className="overflow-hidden rounded-lg border border-border-base">
                <table className="w-full text-sm">
                  <thead className="bg-surface-secondary text-xs font-semibold uppercase tracking-wide text-text-base/55">
                    <tr>
                      <th className="px-3 py-2 text-left">Día</th>
                      <th className="px-3 py-2 text-left">Activo</th>
                      <th className="px-3 py-2 text-left">Hora inicio</th>
                      <th className="px-3 py-2 text-left">Hora fin</th>
                      <th className="px-3 py-2 text-left">Colación (min)</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-border-base">
                    {rows.map((row) => (
                      <tr key={row.diaSemana} className={row.enabled ? '' : 'opacity-40'}>
                        <td className="px-3 py-2 font-medium text-text-base">
                          {DIA_SEMANA_LABELS[row.diaSemana]}
                        </td>
                        <td className="px-3 py-2">
                          <input
                            type="checkbox"
                            checked={row.enabled}
                            onChange={(e) => updateRow(row.diaSemana, 'enabled', e.target.checked)}
                            aria-label={`Activar ${DIA_SEMANA_LABELS[row.diaSemana]}`}
                          />
                        </td>
                        <td className="px-3 py-2">
                          <input
                            type="time"
                            value={row.horaInicio}
                            disabled={!row.enabled}
                            onChange={(e) => updateRow(row.diaSemana, 'horaInicio', e.target.value)}
                            className="rounded border border-border-base bg-surface px-2 py-1 text-xs disabled:opacity-50"
                            aria-label={`Hora inicio ${DIA_SEMANA_LABELS[row.diaSemana]}`}
                          />
                        </td>
                        <td className="px-3 py-2">
                          <input
                            type="time"
                            value={row.horaFin}
                            disabled={!row.enabled}
                            onChange={(e) => updateRow(row.diaSemana, 'horaFin', e.target.value)}
                            className="rounded border border-border-base bg-surface px-2 py-1 text-xs disabled:opacity-50"
                            aria-label={`Hora fin ${DIA_SEMANA_LABELS[row.diaSemana]}`}
                          />
                        </td>
                        <td className="px-3 py-2">
                          <input
                            type="number"
                            min={0}
                            value={row.minutosColacion}
                            disabled={!row.enabled}
                            onChange={(e) => updateRow(row.diaSemana, 'minutosColacion', e.target.value)}
                            className="w-16 rounded border border-border-base bg-surface px-2 py-1 text-xs disabled:opacity-50"
                            aria-label={`Minutos colación ${DIA_SEMANA_LABELS[row.diaSemana]}`}
                          />
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>

            <div className="flex gap-2">
              <button
                type="submit"
                disabled={isUpdating}
                className="rounded-lg bg-primary-600 px-4 py-2 text-sm font-medium text-white hover:bg-primary-700 disabled:opacity-50"
              >
                {isUpdating ? 'Guardando...' : 'Guardar cambios'}
              </button>
              <button
                type="button"
                onClick={onClose}
                className="rounded-lg border border-border-base px-4 py-2 text-sm hover:bg-surface-secondary"
              >
                Cancelar
              </button>
            </div>
          </form>
        )}
      </div>
    </div>
  );
}
