import { useEffect, useState } from "react";
import { Card, CardContent, CardHeader, CardTitle } from "../components/ui/card";
import { EmptyState } from "../components/ui/empty-state";
import { api } from "../lib/api";
import { formatDateTime } from "../lib/constants";

export function DashboardPage() {
  const [summary, setSummary] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    loadSummary();
  }, []);

  async function loadSummary() {
    try {
      setSummary(await api.get("/dashboard/summary"));
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  const cards = summary
    ? [
        { label: "Total de productos", value: summary.totalProducts },
        { label: "Total de proveedores", value: summary.totalSuppliers },
        { label: "Total de lotes", value: summary.totalLots },
        { label: "Stock total disponible", value: summary.totalAvailableStock },
        { label: "Productos activos", value: summary.activeProducts },
        { label: "Productos deshabilitados", value: summary.disabledProducts },
        { label: "Productos descontinuados", value: summary.discontinuedProducts },
      ]
    : [];

  return (
    <div className="grid gap-6">
      <div>
        <h1 className="page-title">Panel principal</h1>
        <p className="mt-2 text-sm text-muted-foreground">Resumen rápido del estado actual del inventario y últimos movimientos.</p>
      </div>

      {error ? <p className="rounded-2xl bg-destructive/10 px-4 py-3 text-sm text-destructive">{error}</p> : null}

      <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-4">
        {cards.map((card) => (
          <Card key={card.label}>
            <CardContent className="py-6">
              <p className="text-sm text-muted-foreground">{card.label}</p>
              <p className="mt-3 text-3xl font-semibold text-foreground">{card.value}</p>
            </CardContent>
          </Card>
        ))}
      </div>

      <div className="grid gap-6 xl:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle>Últimas entradas</CardTitle>
          </CardHeader>
          <CardContent>
            {summary?.latestEntries?.length ? (
              <div className="grid gap-3">
                {summary.latestEntries.map((item) => (
                  <div key={item.id} className="rounded-3xl border border-border/70 bg-secondary/35 p-4">
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <p className="font-semibold">{item.productCode} - {item.productName}</p>
                      <span className="text-sm text-muted-foreground">{item.quantity} unidades</span>
                    </div>
                    <p className="mt-2 text-sm text-muted-foreground">Lote: {item.lotNumber}</p>
                    <p className="mt-1 text-sm text-muted-foreground">Registró: {item.performedBy}</p>
                    <p className="mt-1 text-sm text-muted-foreground">Fecha: {formatDateTime(item.date)}</p>
                  </div>
                ))}
              </div>
            ) : (
              <EmptyState title="Sin entradas recientes" description="Registra una entrada para comenzar a ver movimientos aquí." />
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Últimas salidas</CardTitle>
          </CardHeader>
          <CardContent>
            {summary?.latestExits?.length ? (
              <div className="grid gap-3">
                {summary.latestExits.map((item) => (
                  <div key={item.id} className="rounded-3xl border border-border/70 bg-secondary/35 p-4">
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <p className="font-semibold">{item.productCode} - {item.productName}</p>
                      <span className="text-sm text-muted-foreground">{item.quantity} unidades</span>
                    </div>
                    <p className="mt-2 text-sm text-muted-foreground">Lote: {item.lotNumber}</p>
                    <p className="mt-1 text-sm text-muted-foreground">Cliente: {item.contextName}</p>
                    <p className="mt-1 text-sm text-muted-foreground">Fecha: {formatDateTime(item.date)}</p>
                  </div>
                ))}
              </div>
            ) : (
              <EmptyState title="Sin salidas recientes" description="Cuando registres ventas, aparecerán en esta sección." />
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}

