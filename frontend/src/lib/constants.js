export const apiBaseUrl = import.meta.env.VITE_API_BASE_URL || "/api";

export const supplierStatusOptions = [
  { value: 1, label: "Activo" },
  { value: 2, label: "Inactivo" },
];

export const userStatusOptions = [
  { value: 1, label: "Activo" },
  { value: 2, label: "Inactivo" },
];

export const booleanOptions = [
  { value: "true", label: "Activo" },
  { value: "false", label: "Inactivo" },
];

export function getStatusLabel(options, value) {
  return options.find((item) => item.value === value)?.label ?? "Sin definir";
}

export function formatDate(value) {
  if (!value) {
    return "-";
  }

  return new Intl.DateTimeFormat("es-GT", {
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
  }).format(new Date(value));
}

export function formatDateTime(value) {
  if (!value) {
    return "-";
  }

  return new Intl.DateTimeFormat("es-GT", {
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
    hour: "2-digit",
    minute: "2-digit",
  }).format(new Date(value));
}

export function formatCurrency(value) {
  return new Intl.NumberFormat("es-GT", {
    style: "currency",
    currency: "GTQ",
    minimumFractionDigits: 2,
  }).format(Number(value || 0));
}
