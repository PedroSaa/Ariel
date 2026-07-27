import { useState } from 'react';
import { describe, expect, it, vi } from 'vitest';
import { fireEvent, render, screen } from '@testing-library/react';
import InboxTemplate from './InboxTemplate';
import type { PaginatedBandeja, BandejaItem } from '../../types/bandeja';

vi.mock('../organisms/InboxPanel', () => ({
  default: () => <div data-testid="inbox-panel" />,
}));

vi.mock('../organisms/FilterPanel', () => ({
  default: () => <div data-testid="filter-panel" />,
}));

vi.mock('../organisms/ActionBar', () => ({
  default: () => <div data-testid="action-bar" />,
}));

vi.mock('../organisms/InboxDocumentDetail', () => ({
  default: ({ row }: { row: BandejaItem }) => <div data-testid="inbox-document-detail">{row.id}</div>,
}));

vi.mock('../molecules/Pagination', () => ({
  default: () => <div data-testid="pagination" />,
}));

vi.mock('../organisms/DataGrid', () => ({
  default: (props: any) => (
    <div>
      <button type="button" onClick={() => props.onRowClick?.(props.data[0])}>open-row</button>
      {props.expandedId && props.renderExpanded ? props.renderExpanded(props.data[0]) : null}
    </div>
  ),
  EstadoBadge: ({ estado }: { estado: string }) => <span>{estado}</span>,
}));

const row: BandejaItem = {
  id: 'doc-1',
  correlativo: 123,
  numero: 'REC-2026-0001',
  fecha: '2026-05-16',
  formato: 'REC',
  remitente: 'Ministerio de Salud',
  destinatario: 'Oficina de Partes',
  estado: 'Pendiente',
  prioridad: 'Alta',
  materia: 'Oficio de prueba para bandeja',
  destacado: true,
  indicadores: {
    tieneTareas: true,
    tieneImagen: false,
    tieneAdjuntos: true,
    tieneReferencias: false,
    tieneObservaciones: false,
    tieneFirma: true,
  },
};

const data: PaginatedBandeja = {
  items: [row],
  totalItems: 1,
  pagina: 1,
  totalPaginas: 1,
};

function Harness() {
  const [expandedId, setExpandedId] = useState<string | null>(null);

  return (
    <InboxTemplate
      data={data}
      loading={false}
      filtros={{ pagina: 1, tamanoPagina: 25 }}
      subBandeja="principal"
      selectedIds={[]}
      userRole="Usuario"
      onFiltrosChange={vi.fn()}
      onFiltrosReset={vi.fn()}
      onSubBandejaChange={vi.fn()}
      onSelectRow={vi.fn()}
      onSelectAll={vi.fn()}
      onRowClick={(nextRow) => setExpandedId((prev) => (prev === nextRow.id ? null : nextRow.id))}
      onPaginaChange={vi.fn()}
      onTamanoPaginaChange={vi.fn()}
      onAction={vi.fn()}
      expandedId={expandedId}
    />
  );
}

describe('InboxTemplate accordion detail', () => {
  it('renders the rich document detail in the accordion', () => {
    render(<Harness />);

    fireEvent.click(screen.getByRole('button', { name: 'open-row' }));

    expect(screen.getByTestId('inbox-document-detail')).toHaveTextContent('doc-1');
  });
});
