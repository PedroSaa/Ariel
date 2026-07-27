import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import type {
  AsignacionJornadaDto,
  PaginatedAsignacionesJornadaResponse,
  NivelAsignacion,
  CrearAsignacionJornadaRequest,
} from '../../../types/rrhh';
import type { JornadaResumenDto, PaginatedRrhhResponse } from '../../../types/rrhh';
import { getUsuarios } from '../../../lib/api/admin/adminUsuariosApi';
import { getDepartamentos } from '../../../lib/api/admin/adminDepartamentosApi';

// ─── Types ───────────────────────────────────────────────────────────────────

interface AsignacionesViewProps {
  data: PaginatedAsignacionesJornadaResponse | undefined;
  isLoading: boolean;
  page: number;
  onPageChange: (page: number) => void;
  jornadasData: PaginatedRrhhResponse<JornadaResumenDto> | undefined;
  onCreateSubmit: (req: CrearAsignacionJornadaRequest) => void;
  onFinalizar: (id: string, fechaHasta: string) => void;
  onEliminar: (id: string) => void;
  isCreating: boolean;
}

// ─── Main view ───────────────────────────────────────────────────────────────

export function AsignacionesView({
  data,
  isLoading,
  page,
  onPageChange,
  jornadasData,
  onCreateSubmit,
  onFinalizar,
  onEliminar,
  isCreating,
}: AsignacionesViewProps) {
  const [showCreateForm, setShowCreateForm] = useState(false);

  if (isLoading) {
    return (
      <div className="flex items-center justify-center py-12 text-sm text-text-base/55">
        Cargando asignaciones...
      </div>
    );
  }

  const items = data?.items ?? [];
  const jornadas = jornadasData?.items ?? [];

  return (
    <section className="space-y-4">
      <div className="flex items-start justify-between">
        <div>
          <p className="text-xs font-semibold uppercase tracking-[0.2em] text-primary-700">RRHH</p>
          <h3 className="mt-2 text-xl font-semibold text-text-base">Asignaciones de Jornada</h3>
          <p className="mt-1 text-sm text-text-base/65">
            Asigná plantillas de jornada laboral a funcionarios o departamentos con fechas de vigencia.
          </p>
        </div>
        <button
          onClick={() => setShowCreateForm(true)}
          className="rounded-lg bg-primary-600 px-4 py-2 text-sm font-medium text-white hover:bg-primary-700"
        >
          Nueva asignación
        </button>
      </div>

      {showCreateForm && (
        <CreateAsignacionForm
          jornadas={jornadas}
          isCreating={isCreating}
          onSubmit={(req) => {
            onCreateSubmit(req);
            setShowCreateForm(false);
          }}
          onCancel={() => setShowCreateForm(false)}
        />
      )}

      {items.length === 0 ? (
        <div className="rounded-2xl border border-dashed border-border-base bg-surface-secondary p-6 text-center text-sm text-text-base/55">
          No hay asignaciones registradas todavía.
        </div>
      ) : (
        <div className="overflow-hidden rounded-xl border border-border-base bg-surface">
          <table className="w-full text-sm">
            <thead className="bg-surface-secondary text-left text-xs font-semibold uppercase tracking-wide text-text-base/55">
              <tr>
                <th className="px-4 py-3">Nivel</th>
                <th className="px-4 py-3">Destino</th>
                <th className="px-4 py-3">Jornada</th>
                <th className="px-4 py-3">Desde</th>
                <th className="px-4 py-3">Hasta</th>
                <th className="px-4 py-3">Acciones</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-border-base">
              {items.map((a) => (
                <AsignacionRow
                  key={a.id}
                  asignacion={a}
                  onFinalizar={onFinalizar}
                  onEliminar={onEliminar}
                />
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

// ─── AsignacionRow ────────────────────────────────────────────────────────────

interface AsignacionRowProps {
  asignacion: AsignacionJornadaDto;
  onFinalizar: (id: string, fechaHasta: string) => void;
  onEliminar: (id: string) => void;
}

function AsignacionRow({ asignacion, onFinalizar, onEliminar }: AsignacionRowProps) {
  const [showFinalizarForm, setShowFinalizarForm] = useState(false);
  const [fechaHasta, setFechaHasta] = useState('');

  // Resolve destino display name from the respective admin endpoints
  const { data: usuariosData } = useQuery({
    queryKey: ['admin', 'usuarios', 'all'],
    queryFn: () => getUsuarios(1, 200, { activo: true }),
    enabled: asignacion.nivel === 'Trabajador',
    staleTime: 5 * 60 * 1000,
  });

  const { data: departamentosData } = useQuery({
    queryKey: ['admin', 'departamentos', 'all'],
    queryFn: () => getDepartamentos(true),
    enabled: asignacion.nivel === 'Departamento',
    staleTime: 5 * 60 * 1000,
  });

  const destinoNombre =
    asignacion.nivel === 'Trabajador'
      ? (usuariosData?.items.find((u) => u.id === asignacion.destinoId)?.nombreCompleto ?? asignacion.destinoId)
      : (departamentosData?.find((d) => d.id === asignacion.destinoId)?.nombre ?? asignacion.destinoId);

  function handleFinalizarSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (fechaHasta) {
      onFinalizar(asignacion.id, fechaHasta);
      setShowFinalizarForm(false);
    }
  }

  return (
    <>
      <tr className="hover:bg-surface-secondary">
        <td className="px-4 py-3 text-text-base/65">{asignacion.nivel}</td>
        <td className="px-4 py-3 font-medium text-text-base">{destinoNombre}</td>
        <td className="px-4 py-3 text-text-base/65">{asignacion.jornadaNombre}</td>
        <td className="px-4 py-3 text-text-base/65">{asignacion.fechaDesde}</td>
        <td className="px-4 py-3 text-text-base/65">{asignacion.fechaHasta ?? '—'}</td>
        <td className="px-4 py-3">
          <div className="flex gap-2">
            <button
              onClick={() => setShowFinalizarForm((v) => !v)}
              className="rounded-lg border border-border-base px-3 py-1.5 text-xs hover:bg-surface-secondary"
            >
              Finalizar
            </button>
            <button
              onClick={() => onEliminar(asignacion.id)}
              className="rounded-lg border border-red-200 px-3 py-1.5 text-xs text-red-600 hover:bg-red-50"
            >
              Eliminar
            </button>
          </div>
        </td>
      </tr>
      {showFinalizarForm && (
        <tr>
          <td colSpan={6} className="bg-surface-secondary px-4 pb-3 pt-2">
            <form onSubmit={handleFinalizarSubmit} className="flex items-end gap-3">
              <div className="space-y-1">
                <label
                  htmlFor={`finalizar-fecha-${asignacion.id}`}
                  className="text-xs font-medium text-text-base"
                >
                  Fecha de término
                </label>
                <input
                  id={`finalizar-fecha-${asignacion.id}`}
                  type="date"
                  required
                  value={fechaHasta}
                  onChange={(e) => setFechaHasta(e.target.value)}
                  className="rounded-lg border border-border-base bg-surface px-3 py-1.5 text-sm outline-none focus:border-primary-500"
                />
              </div>
              <button
                type="submit"
                className="rounded-lg bg-primary-600 px-3 py-1.5 text-xs font-medium text-white hover:bg-primary-700"
              >
                Confirmar
              </button>
              <button
                type="button"
                onClick={() => setShowFinalizarForm(false)}
                className="rounded-lg border border-border-base px-3 py-1.5 text-xs hover:bg-surface"
              >
                Cancelar
              </button>
            </form>
          </td>
        </tr>
      )}
    </>
  );
}

// ─── CreateAsignacionForm ─────────────────────────────────────────────────────

interface CreateAsignacionFormProps {
  jornadas: JornadaResumenDto[];
  isCreating: boolean;
  onSubmit: (req: CrearAsignacionJornadaRequest) => void;
  onCancel: () => void;
}

function CreateAsignacionForm({ jornadas, isCreating, onSubmit, onCancel }: CreateAsignacionFormProps) {
  const [nivel, setNivel] = useState<NivelAsignacion>('Trabajador');
  const [destinoId, setDestinoId] = useState('');
  const [jornadaId, setJornadaId] = useState('');
  const [fechaDesde, setFechaDesde] = useState('');
  const [fechaHasta, setFechaHasta] = useState('');

  const { data: usuariosData } = useQuery({
    queryKey: ['admin', 'usuarios', 'all'],
    queryFn: () => getUsuarios(1, 200, { activo: true }),
    enabled: nivel === 'Trabajador',
    staleTime: 5 * 60 * 1000,
  });

  const { data: departamentosData } = useQuery({
    queryKey: ['admin', 'departamentos', 'all'],
    queryFn: () => getDepartamentos(true),
    enabled: nivel === 'Departamento',
    staleTime: 5 * 60 * 1000,
  });

  const usuarios = usuariosData?.items ?? [];
  const departamentos = departamentosData ?? [];

  function handleNivelChange(newNivel: NivelAsignacion) {
    setNivel(newNivel);
    setDestinoId('');
  }

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    onSubmit({
      jornadaId,
      nivel,
      destinoId,
      fechaDesde,
      fechaHasta: fechaHasta || null,
    });
  }

  return (
    <div className="rounded-xl border border-border-base bg-surface p-5 shadow-sm">
      <h4 className="mb-4 font-semibold text-text-base">Nueva asignación de jornada</h4>
      <form onSubmit={handleSubmit} className="space-y-4">
        {/* Nivel */}
        <div className="space-y-1">
          <label htmlFor="asig-nivel" className="text-sm font-medium text-text-base">
            Nivel
          </label>
          <select
            id="asig-nivel"
            value={nivel}
            onChange={(e) => handleNivelChange(e.target.value as NivelAsignacion)}
            required
            className="w-full rounded-lg border border-border-base bg-surface px-3 py-2 text-sm outline-none focus:border-primary-500"
          >
            <option value="Trabajador">Trabajador</option>
            <option value="Departamento">Departamento</option>
          </select>
        </div>

        {/* Destino — conditional on nivel */}
        {nivel === 'Trabajador' ? (
          <div className="space-y-1">
            <label htmlFor="asig-funcionario" className="text-sm font-medium text-text-base">
              Funcionario
            </label>
            <select
              id="asig-funcionario"
              value={destinoId}
              onChange={(e) => setDestinoId(e.target.value)}
              required
              className="w-full rounded-lg border border-border-base bg-surface px-3 py-2 text-sm outline-none focus:border-primary-500"
            >
              <option value="">Seleccionar funcionario...</option>
              {usuarios.map((u) => (
                <option key={u.id} value={u.id}>
                  {u.nombreCompleto}
                </option>
              ))}
            </select>
          </div>
        ) : (
          <div className="space-y-1">
            <label htmlFor="asig-departamento" className="text-sm font-medium text-text-base">
              Departamento
            </label>
            <select
              id="asig-departamento"
              value={destinoId}
              onChange={(e) => setDestinoId(e.target.value)}
              required
              className="w-full rounded-lg border border-border-base bg-surface px-3 py-2 text-sm outline-none focus:border-primary-500"
            >
              <option value="">Seleccionar departamento...</option>
              {departamentos.map((d) => (
                <option key={d.id} value={d.id}>
                  {d.nombre}
                </option>
              ))}
            </select>
          </div>
        )}

        {/* Jornada */}
        <div className="space-y-1">
          <label htmlFor="asig-jornada" className="text-sm font-medium text-text-base">
            Jornada
          </label>
          <select
            id="asig-jornada"
            value={jornadaId}
            onChange={(e) => setJornadaId(e.target.value)}
            required
            className="w-full rounded-lg border border-border-base bg-surface px-3 py-2 text-sm outline-none focus:border-primary-500"
          >
            <option value="">Seleccionar jornada...</option>
            {jornadas
              .filter((j) => j.activa)
              .map((j) => (
                <option key={j.id} value={j.id}>
                  {j.nombre}
                </option>
              ))}
          </select>
        </div>

        {/* Fecha desde */}
        <div className="space-y-1">
          <label htmlFor="asig-fecha-desde" className="text-sm font-medium text-text-base">
            Fecha desde
          </label>
          <input
            id="asig-fecha-desde"
            type="date"
            value={fechaDesde}
            onChange={(e) => setFechaDesde(e.target.value)}
            required
            className="w-full rounded-lg border border-border-base bg-surface px-3 py-2 text-sm outline-none focus:border-primary-500"
          />
        </div>

        {/* Fecha hasta (optional) */}
        <div className="space-y-1">
          <label htmlFor="asig-fecha-hasta" className="text-sm font-medium text-text-base">
            Fecha hasta (opcional)
          </label>
          <input
            id="asig-fecha-hasta"
            type="date"
            value={fechaHasta}
            onChange={(e) => setFechaHasta(e.target.value)}
            className="w-full rounded-lg border border-border-base bg-surface px-3 py-2 text-sm outline-none focus:border-primary-500"
          />
        </div>

        <div className="flex gap-2">
          <button
            type="submit"
            disabled={isCreating}
            className="rounded-lg bg-primary-600 px-4 py-2 text-sm font-medium text-white hover:bg-primary-700 disabled:opacity-50"
          >
            {isCreating ? 'Guardando...' : 'Crear asignación'}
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
