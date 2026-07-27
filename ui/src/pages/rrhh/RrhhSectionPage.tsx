interface RrhhSectionPageProps {
  title: string;
  description: string;
  emptyMessage: string;
}

export default function RrhhSectionPage({ title, description, emptyMessage }: RrhhSectionPageProps) {
  return (
    <section className="space-y-4">
      <div>
        <p className="text-xs font-semibold uppercase tracking-[0.2em] text-primary-700">RRHH</p>
        <h3 className="mt-2 text-xl font-semibold text-text-base">{title}</h3>
        <p className="mt-2 text-sm text-text-base/65">{description}</p>
      </div>

      <div className="rounded-2xl border border-dashed border-border-base bg-surface-secondary p-4 text-sm text-text-base/65">
        {emptyMessage}
      </div>
    </section>
  );
}
