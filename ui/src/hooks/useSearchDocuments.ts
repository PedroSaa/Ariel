import { useState, useCallback } from 'react';
import { useQuery } from '@tanstack/react-query';
import { searchDocumentos } from '../lib/api/documentos';
import type { DocumentoSearchFilters, SortState } from '../types/search';

function defaultFiltros(): DocumentoSearchFilters {
  return {
    pagina: 1,
    tamanoPagina: 25,
  };
}

export function useSearchDocuments() {
  const [filtros, setFiltrosState] = useState<DocumentoSearchFilters>(defaultFiltros);
  const [sort, setSortState] = useState<SortState | null>(null);

  const queryKey = ['documentos-search', filtros] as const;

  const { data, isLoading, isError, error } = useQuery({
    queryKey,
    queryFn: () => searchDocumentos(filtros),
    placeholderData: (prev) => prev,
  });

  const setFiltros = useCallback((partial: Partial<DocumentoSearchFilters>) => {
    setFiltrosState((prev) => {
      const next = { ...prev, ...partial };
      // Reset page to 1 when filters change (except explicit page change)
      if (!('pagina' in partial)) {
        next.pagina = 1;
      }
      return next;
    });
  }, []);

  const resetFiltros = useCallback(() => {
    setFiltrosState(defaultFiltros());
    setSortState(null);
  }, []);

  const setPagina = useCallback((pagina: number) => {
    setFiltrosState((prev) => ({ ...prev, pagina }));
  }, []);

  const setTamanoPagina = useCallback((tamanoPagina: number) => {
    setFiltrosState((prev) => ({ ...prev, tamanoPagina, pagina: 1 }));
  }, []);

  const handleSort = useCallback(
    (column: string) => {
      setSortState((prev) => {
        let next: SortState | null;
        if (!prev || prev.column !== column) {
          next = { column, direction: 'asc' };
        } else if (prev.direction === 'asc') {
          next = { column, direction: 'desc' };
        } else {
          next = null;
        }
        // Update filters with sort params
        setFiltrosState((f) => ({
          ...f,
          pagina: 1,
          sort: next?.column,
          dir: next?.direction,
        }));
        return next;
      });
    },
    [],
  );

  return {
    data,
    isLoading,
    isError,
    error,
    filtros,
    sort,
    setFiltros,
    resetFiltros,
    setPagina,
    setTamanoPagina,
    handleSort,
  };
}
