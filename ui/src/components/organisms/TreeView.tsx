import { useState } from 'react';
import Badge from '../atoms/Badge';
import type { TreeNode } from '../../types/expediente';

interface TreeViewProps {
  nodes: TreeNode[];
  loading?: boolean;
  emptyMessage?: string;
}

function TreeNodeRow({
  node,
  depth,
}: {
  node: TreeNode;
  depth: number;
}) {
  const [expanded, setExpanded] = useState(true);
  const hasChildren = node.hijos && node.hijos.length > 0;
  const isHito = node.tipo === 'Hito';

  return (
    <div>
      <button
        onClick={() => hasChildren && setExpanded((v) => !v)}
        className={[
          'flex items-center gap-2 w-full px-3 py-2 text-left text-sm transition-colors',
          'hover:bg-surface-secondary',
          !hasChildren && 'cursor-default',
        ].join(' ')}
        style={{ paddingLeft: `${12 + depth * 20}px` }}
      >
        {/* Toggle icon */}
        <span className="w-4 h-4 flex items-center justify-center text-text-base/45 shrink-0">
          {hasChildren ? (
            <svg
              viewBox="0 0 16 16"
              fill="none"
              stroke="currentColor"
              strokeWidth={2}
              className={[
                'w-3 h-3 transition-transform duration-150',
                expanded && 'rotate-90',
              ].join(' ')}
            >
              <path d="M6 4l4 4-4 4" strokeLinecap="round" strokeLinejoin="round" />
            </svg>
          ) : (
            <span className="block w-2 h-2 rounded-full bg-border-base" />
          )}
        </span>

        {/* Icon */}
        <span className="shrink-0 text-text-base/65">
          {isHito ? (
            node.completado ? (
              <svg className="w-4 h-4 text-primary-700" viewBox="0 0 20 20" fill="currentColor">
                <path
                  fillRule="evenodd"
                  d="M16.707 5.293a1 1 0 010 1.414l-8 8a1 1 0 01-1.414 0l-4-4a1 1 0 011.414-1.414L8 12.586l7.293-7.293a1 1 0 011.414 0z"
                  clipRule="evenodd"
                />
              </svg>
            ) : (
              <svg className="w-4 h-4 text-primary-600" viewBox="0 0 20 20" fill="currentColor">
                <path d="M5 3a2 2 0 00-2 2v2a2 2 0 002 2h2a2 2 0 002-2V5a2 2 0 00-2-2H5zm0 8a2 2 0 00-2 2v2a2 2 0 002 2h2a2 2 0 002-2v-2a2 2 0 00-2-2H5zm6-6a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2h-2a2 2 0 01-2-2V5zm0 8a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2h-2a2 2 0 01-2-2v-2z" />
              </svg>
            )
          ) : (
            <svg className="w-4 h-4 text-primary-600" viewBox="0 0 20 20" fill="currentColor">
              <path
                fillRule="evenodd"
                d="M4 4a2 2 0 012-2h4.586A2 2 0 0112 2.586L15.414 6A2 2 0 0116 7.414V16a2 2 0 01-2 2H6a2 2 0 01-2-2V4z"
                clipRule="evenodd"
              />
            </svg>
          )}
        </span>

        {/* Label */}
        <span
          className={[
            'truncate',
            node.completado ? 'text-text-base/45 line-through' : 'text-text-base',
          ].join(' ')}
        >
          {node.titulo}
        </span>

        {/* Badge */}
        <span className="ml-auto shrink-0">
          <Badge variant={isHito ? 'warning' : 'info'} size="sm">
            {node.tipo}
          </Badge>
        </span>
      </button>

      {hasChildren && expanded && (
        <div>
          {node.hijos.map((child) => (
            <TreeNodeRow key={child.id} node={child} depth={depth + 1} />
          ))}
        </div>
      )}
    </div>
  );
}

export default function TreeView({
  nodes,
  loading = false,
  emptyMessage = 'No hay elementos que mostrar.',
}: TreeViewProps) {
  if (loading) {
    return (
      <div className="animate-pulse space-y-2 p-4">
        {Array.from({ length: 5 }).map((_, i) => (
          <div
            key={i}
            className="h-8 rounded bg-surface-secondary"
            style={{ width: `${70 + (i % 3) * 15}%` }}
          />
        ))}
      </div>
    );
  }

  if (!nodes || nodes.length === 0) {
    return (
      <div className="p-8 text-center text-sm text-text-base/45">{emptyMessage}</div>
    );
  }

  return (
    <div className="rounded border border-border-base bg-surface divide-y divide-border-base">
      {nodes.map((node) => (
        <TreeNodeRow key={node.id} node={node} depth={0} />
      ))}
    </div>
  );
}
