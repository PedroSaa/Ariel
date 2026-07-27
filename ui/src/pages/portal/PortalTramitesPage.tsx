import { useEffect, useMemo, useState, type FormEvent } from 'react';
import Badge from '../../components/atoms/Badge';
import Button from '../../components/atoms/Button';
import Input from '../../components/atoms/Input';
import Spinner from '../../components/atoms/Spinner';
import { usePortalTramite, usePortalTramites } from '../../hooks/usePortal';

const PAGE_SIZE = 6;

export default function PortalTramitesPage() {
  const [draftQuery, setDraftQuery] = useState('');
  const [query, setQuery] = useState('');
  const [page, setPage] = useState(1);
  const [selectedId, setSelectedId] = useState<string | null>(null);

  const tramitesQuery = usePortalTramites({ q: query || undefined, page, pageSize: PAGE_SIZE });
  const tramiteDetailQuery = usePortalTramite(selectedId);

  const tramites = tramitesQuery.data?.items ?? [];
  const totalCount = tramitesQuery.data?.totalCount ?? 0;
  const totalPages = tramitesQuery.data?.totalPages ?? 1;

  useEffect(() => {
    if (tramites.length > 0 && !tramites.some((item) => item.id === selectedId)) {
      setSelectedId(tramites[0].id);
    }
  }, [selectedId, tramites]);

  const selectedTramite = useMemo(
    () => tramiteDetailQuery.data ?? tramites.find((item) => item.id === selectedId) ?? null,
    [selectedId, tramiteDetailQuery.data, tramites],
  );

  const handleSearch = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setPage(1);
    setSelectedId(null);
    setQuery(draftQuery.trim());
  };

  return (
    <section className="space-y-6">
      <div>
        <p className="text-sm font-semibold uppercase tracking-[0.2em] text-primary-700">Trámites</p>
        <h2 className="mt-2 text-2xl font-bold text-text-base">Consulta pública de trámites</h2>
        <p className="mt-3 max-w-2xl text-text-base/65">
          Buscá trámites publicados sin iniciar sesión. La consulta es pública y no depende del portal interno.
        </p>
      </div>

      <form onSubmit={handleSearch} className="flex flex-col gap-3 rounded-2xl border border-border-base bg-surface p-4 shadow-sm md:flex-row">
        <Input
          value={draftQuery}
          onChange={(event) => setDraftQuery(event.target.value)}
          placeholder="Buscar por nombre, categoría o requisito"
          className="flex-1"
        />
        <Button type="submit" variant="primary">Buscar</Button>
      </form>

      {tramitesQuery.isError && (
        <div className="rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700">
          No se pudo cargar la consulta pública de trámites.
        </div>
      )}

      {tramitesQuery.isLoading ? (
        <div className="flex justify-center py-12"><Spinner size="lg" /></div>
      ) : (
        <div className="grid gap-4 lg:grid-cols-[1.2fr_0.8fr]">
          <div className="space-y-3">
            <div className="flex items-center justify-between text-sm text-text-base/55">
              <span>{totalCount} trámite{totalCount === 1 ? '' : 's'} publicado{totalCount === 1 ? '' : 's'}</span>
              <span>Página {page} de {totalPages}</span>
            </div>

            {tramites.length === 0 ? (
              <div className="rounded-2xl border border-border-base bg-surface p-6 text-sm text-text-base/55 shadow-sm">
                No hubo coincidencias para la búsqueda actual.
              </div>
            ) : (
              <div className="grid gap-3">
                {tramites.map((tramite) => (
                  <button
                    key={tramite.id}
                    type="button"
                    onClick={() => setSelectedId(tramite.id)}
                    className={`rounded-2xl border bg-surface p-5 text-left shadow-sm transition hover:border-primary-300 ${selectedId === tramite.id ? 'border-primary-400 ring-1 ring-primary-200' : 'border-border-base'}`}
                  >
                    <div className="flex flex-wrap items-start justify-between gap-2">
                      <div>
                        <h3 className="text-lg font-semibold text-text-base">{tramite.titulo}</h3>
                        <p className="mt-1 text-sm text-text-base/65">{tramite.resumen}</p>
                      </div>
                      <Badge variant={tramite.enLinea ? 'success' : 'neutral'}>{tramite.enLinea ? 'En línea' : 'Presencial'}</Badge>
                    </div>

                    <div className="mt-3 flex flex-wrap gap-2 text-xs text-text-base/55">
                      <span>{tramite.categoria}</span>
                      {tramite.plazoDias != null && <span>Plazo estimado: {tramite.plazoDias} días</span>}
                    </div>
                  </button>
                ))}
              </div>
            )}

            {totalPages > 1 && (
              <div className="flex items-center justify-between rounded-2xl border border-border-base bg-surface px-4 py-3 text-sm shadow-sm">
                <Button type="button" variant="ghost" disabled={page <= 1} onClick={() => setPage((current) => Math.max(1, current - 1))}>Anterior</Button>
                <span className="text-text-base/55">{page} / {totalPages}</span>
                <Button type="button" variant="ghost" disabled={page >= totalPages} onClick={() => setPage((current) => Math.min(totalPages, current + 1))}>Siguiente</Button>
              </div>
            )}
          </div>

          <aside className="rounded-2xl border border-border-base bg-surface p-5 shadow-sm">
            {selectedTramite ? (
              <div className="space-y-4">
                <div>
                  <p className="text-xs font-semibold uppercase tracking-[0.18em] text-primary-700">Detalle público</p>
                  <h3 className="mt-2 text-xl font-semibold text-text-base">{selectedTramite.titulo}</h3>
                  <p className="mt-2 text-sm text-text-base/65">{selectedTramite.descripcion}</p>
                </div>

                <div className="flex flex-wrap gap-2 text-xs">
                  <Badge variant={selectedTramite.enLinea ? 'success' : 'neutral'}>{selectedTramite.enLinea ? 'En línea' : 'Presencial'}</Badge>
                  <Badge variant="info">{selectedTramite.categoria}</Badge>
                </div>

                <div>
                  <p className="text-sm font-semibold text-text-base">Requisitos</p>
                  <ul className="mt-2 space-y-2 text-sm text-text-base/65">
                    {selectedTramite.requisitos.map((requisito) => (
                      <li key={requisito} className="rounded-lg bg-surface-secondary px-3 py-2">{requisito}</li>
                    ))}
                  </ul>
                </div>

                {selectedTramite.urlAtencion && (
                  <p className="text-sm text-text-base/65">
                    Canal relacionado: <span className="font-medium text-text-base">{selectedTramite.urlAtencion}</span>
                  </p>
                )}
              </div>
            ) : (
              <div className="text-sm text-text-base/55">
                Seleccioná un trámite para ver su resumen público.
              </div>
            )}
          </aside>
        </div>
      )}
    </section>
  );
}
