export function EmptyState({ title, description }) {
  return (
    <div className="rounded-3xl border border-dashed border-border/70 bg-secondary/40 px-6 py-10 text-center">
      <p className="text-lg font-semibold text-foreground">{title}</p>
      <p className="mt-2 text-sm text-muted-foreground">{description}</p>
    </div>
  );
}
