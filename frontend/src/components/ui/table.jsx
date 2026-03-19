import { cn } from "../../lib/utils";

export function Table({ className, ...props }) {
  return (
    <div className="overflow-hidden rounded-3xl border border-border/70">
      <div className="overflow-x-auto">
        <table className={cn("min-w-full bg-white/80 text-sm", className)} {...props} />
      </div>
    </div>
  );
}

export function TableHeader({ className, ...props }) {
  return <thead className={cn("bg-secondary/65", className)} {...props} />;
}

export function TableBody(props) {
  return <tbody {...props} />;
}

export function TableRow({ className, ...props }) {
  return <tr className={cn("border-t border-border/70", className)} {...props} />;
}

export function TableHead({ className, ...props }) {
  return <th className={cn("px-4 py-3 text-left text-xs font-semibold uppercase tracking-wide text-muted-foreground", className)} {...props} />;
}

export function TableCell({ className, ...props }) {
  return <td className={cn("px-4 py-3 align-top text-foreground", className)} {...props} />;
}
