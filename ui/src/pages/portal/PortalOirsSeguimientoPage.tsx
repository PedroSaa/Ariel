import { useState, type FormEvent } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { AlertTriangle, CheckCircle2, Clock, FileText, MessageSquare, Search } from 'lucide-react';
import Badge from '../../components/atoms/Badge';
import Button from '../../components/atoms/Button';
import Input from '../../components/atoms/Input';
import Label from '../../components/atoms/Label';
import { usePortalOirsSeguimiento } from '../../hooks/usePortal';

type BadgeVariant = 'default' | 'success' | 'warning' | 'danger' | 'info' | 'neutral';

const ESTADO_META: Record<string, { label: string; variant: BadgeVariant }> = {
  Recibido: { label: 'Recibido', variant: 'neutral' },
  EnGestion: { label: 'En gestión', variant: 'warning' },
  Derivado: { label: 'Derivado', variant: 'info' },
  Respondido: { label: 'Respondido', variant: 'info' },
  Cerrado: { label: 'Cerrado', variant: 'success' },
};

function formatDate(value?: string | null) {
  if (!value) return '—';
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? value : date.toLocaleString('es-CL');
}

export default function PortalOirsSeguimientoPage() {
  const [searchParams, setSearchParams] = useSearchParams();
  const [codigoInput, setCodigoInput] = useState(searchParams.get('codigo') ?? '');
  const codigo = searchParams.get('codigo') ?? '';

  const query = usePortalOirsSeguimiento(codigo || null);

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault();
    const value = codigoInput.trim();
    setSearchParams(value ? { codigo: value } : {});
  };

  const isNotFound = query.isError
    && (query.error as { response?: { status?: number } })?.response?.status === 404;

  const estado = query.data ? ESTADO_META[query.data.estado] : undefined;

  return (
    <section className="mx-auto max-w-3xl space-y-6">
      <div>
        <p className="text-xs font-semibold uppercase tracking-[0.24em] text-primary-700">OIRS</p>
        <h2 className="mt-2 text-2xl font-bold text-text-base">Seguimiento de solicitud</h2>
        <p className="mt-2 text-text-base/65">
          Ingresá el código de seguimiento que recibiste al enviar tu solicitud para consultar su estado.
        </p>
      </div>

      <form
        onSubmit={handleSubmit}
        className="flex flex-col gap-3 rounded-2xl border border-border-base bg-surface p-5 shadow-sm sm:flex-row sm:items-end"
      >
        <div className="flex-1">
          <Label htmlFor="codigo-seguimiento">Código de seguimiento</Label>
          <Input
            id="codigo-seguimiento"
            placeholder="OIRS-2026-0001"
            value={codigoInput}
            onChange={(e) => setCodigoInput(e.target.value)}
          />
        </div>
        <Button type="submit" variant="primary" loading={query.isFetching} disabled={!codigoInput.trim()}>
          <Search className="mr-1.5 h-4 w-4" aria-hidden />
          Consultar
        </Button>
      </form>

      {codigo && isNotFound && (
        <div className="flex items-start gap-3 rounded-xl border border-warning/40 bg-warning/10 p-4 text-sm text-text-base/80">
          <AlertTriangle className="mt-0.5 h-5 w-5 shrink-0 text-warning" aria-hidden />
          <p>
            No encontramos ninguna solicitud con el código <span className="font-mono font-semibold">{codigo}</span>.
            Verificá que esté bien escrito (formato <span className="font-mono">OIRS-AAAA-NNNN</span>).
          </p>
        </div>
      )}

      {codigo && query.isError && !isNotFound && (
        <div className="flex items-start gap-3 rounded-xl border border-error/40 bg-error/10 p-4 text-sm text-error">
          <AlertTriangle className="mt-0.5 h-5 w-5 shrink-0" aria-hidden />
          <p>No se pudo consultar el estado. Intentá nuevamente en unos minutos.</p>
        </div>
      )}

      {query.data && (
        <div className="overflow-hidden rounded-2xl border border-border-base bg-surface shadow-sm">
          <div className="flex flex-wrap items-center justify-between gap-3 border-b border-border-base bg-primary-50 px-6 py-4">
            <div>
              <p className="text-xs uppercase tracking-wide text-text-base/55">Código de seguimiento</p>
              <p className="font-mono text-lg font-semibold text-primary-700">{query.data.codigoSeguimiento}</p>
            </div>
            <Badge variant={estado?.variant ?? 'neutral'} size="md">
              {estado?.label ?? query.data.estado}
            </Badge>
          </div>

          <div className="space-y-4 px-6 py-5">
            <div className="flex items-start gap-3">
              <FileText className="mt-0.5 h-5 w-5 shrink-0 text-primary-600" aria-hidden />
              <div>
                <p className="text-xs uppercase tracking-wide text-text-base/55">Materia</p>
                <p className="text-sm text-text-base">{query.data.materia}</p>
              </div>
            </div>

            <div className="grid gap-4 sm:grid-cols-3">
              <TimelineItem icon={<Clock className="h-4 w-4" />} label="Ingresada" value={formatDate(query.data.creadoEn)} />
              <TimelineItem icon={<Clock className="h-4 w-4" />} label="Actualizada" value={formatDate(query.data.actualizadoEn)} />
              {query.data.respondidoEn && (
                <TimelineItem icon={<MessageSquare className="h-4 w-4" />} label="Respondida" value={formatDate(query.data.respondidoEn)} />
              )}
              {query.data.cerradoEn && (
                <TimelineItem icon={<CheckCircle2 className="h-4 w-4" />} label="Cerrada" value={formatDate(query.data.cerradoEn)} />
              )}
            </div>

            {query.data.respuestaOficial && (
              <div className="rounded-xl border border-primary-200 bg-primary-50/60 p-4">
                <p className="flex items-center gap-2 text-sm font-semibold text-primary-700">
                  <MessageSquare className="h-4 w-4" aria-hidden />
                  Respuesta oficial
                </p>
                <p className="mt-2 whitespace-pre-wrap text-sm text-text-base">{query.data.respuestaOficial}</p>
              </div>
            )}
          </div>
        </div>
      )}

      <p className="text-sm text-text-base/55">
        ¿Todavía no ingresaste una solicitud?{' '}
        <Link to="/portal/oirs" className="font-medium text-primary-700 hover:underline">Ingresá una acá</Link>.
      </p>
    </section>
  );
}

function TimelineItem({ icon, label, value }: { icon: React.ReactNode; label: string; value: string }) {
  return (
    <div className="rounded-lg border border-border-base bg-surface-secondary/60 px-3 py-2.5">
      <p className="flex items-center gap-1.5 text-xs uppercase tracking-wide text-text-base/55">
        <span className="text-primary-600">{icon}</span>
        {label}
      </p>
      <p className="mt-1 text-sm text-text-base">{value}</p>
    </div>
  );
}
