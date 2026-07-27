import { describe, it, expect, vi } from 'vitest';
import { render, screen, fireEvent } from '@testing-library/react';
import DataGrid, { type ColumnDef } from './DataGrid';

interface TestRow {
  id: string;
  name: string;
  value: number;
}

const columns: ColumnDef<TestRow>[] = [
  { key: 'name', header: 'Name', sortable: true },
  { key: 'value', header: 'Value', sortable: true },
];

const data: TestRow[] = [
  { id: '1', name: 'Alice', value: 100 },
  { id: '2', name: 'Bob', value: 200 },
];

describe('DataGrid sort', () => {
  it('renders sort indicators on sortable columns', () => {
    render(
      <DataGrid<TestRow>
        columns={columns}
        data={data}
        sortColumn="name"
        sortDirection="asc"
        onSort={vi.fn()}
      />,
    );

    const nameHeader = screen.getByText('Name');
    expect(nameHeader.parentElement?.textContent).toContain('\u2191');
  });

  it('shows descending indicator when sort direction is desc', () => {
    render(
      <DataGrid<TestRow>
        columns={columns}
        data={data}
        sortColumn="name"
        sortDirection="desc"
        onSort={vi.fn()}
      />,
    );

    const nameHeader = screen.getByText('Name');
    expect(nameHeader.parentElement?.textContent).toContain('\u2193');
  });

  it('calls onSort with column key when clicking sortable header', () => {
    const onSort = vi.fn();
    render(
      <DataGrid<TestRow>
        columns={columns}
        data={data}
        onSort={onSort}
      />,
    );

    const nameHeader = screen.getByText('Name');
    fireEvent.click(nameHeader);
    expect(onSort).toHaveBeenCalledWith('name');
  });

  it('does not show indicators when no sort is active', () => {
    render(
      <DataGrid<TestRow>
        columns={columns}
        data={data}
        onSort={vi.fn()}
      />,
    );

    const nameHeader = screen.getByText('Name');
    // No arrow indicator text in the header
    expect(nameHeader.textContent).toBe('Name');
  });

  it('sets aria-sort attribute correctly', () => {
    render(
      <DataGrid<TestRow>
        columns={columns}
        data={data}
        sortColumn="value"
        sortDirection="asc"
        onSort={vi.fn()}
      />,
    );

    const valueHeader = screen.getByText('Value').closest('th');
    expect(valueHeader).toHaveAttribute('aria-sort', 'ascending');
  });

  it('non-sortable columns are not clickable for sort', () => {
    const onSort = vi.fn();
    const nonSortableCols: ColumnDef<TestRow>[] = [
      { key: 'name', header: 'Name' },
    ];

    render(
      <DataGrid<TestRow>
        columns={nonSortableCols}
        data={data}
        onSort={onSort}
      />,
    );

    const nameHeader = screen.getByText('Name');
    fireEvent.click(nameHeader);
    expect(onSort).not.toHaveBeenCalled();
  });

  it('activates a clickable row with Enter or Space', () => {
    const onRowClick = vi.fn();
    render(
      <DataGrid<TestRow>
        columns={columns}
        data={data}
        onRowClick={onRowClick}
      />,
    );

    const row = screen.getByText('Alice').closest('tr');
    expect(row).toBeTruthy();

    fireEvent.keyDown(row as HTMLTableRowElement, { key: 'Enter' });
    fireEvent.keyDown(row as HTMLTableRowElement, { key: ' ' });

    expect(onRowClick).toHaveBeenNthCalledWith(1, data[0]);
    expect(onRowClick).toHaveBeenNthCalledWith(2, data[0]);
  });
});
