import { cn } from "../../lib/utils";

export function Badge({ className, tone = "neutral", ...props }) {
  const tones = {
    neutral: "bg-secondary text-secondary-foreground",
    success: "bg-emerald-100 text-emerald-700",
    warning: "bg-amber-100 text-amber-700",
    danger: "bg-red-100 text-red-700",
    info: "bg-cyan-100 text-cyan-700",
  };

  return <span className={cn("inline-flex items-center rounded-full px-3 py-1 text-xs font-medium", tones[tone], className)} {...props} />;
}
