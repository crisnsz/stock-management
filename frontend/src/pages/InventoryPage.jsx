import { useEffect, useState } from "react";
import { Badge } from "../components/ui/badge";
import { Button } from "../components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "../components/ui/card";
import { EmptyState } from "../components/ui/empty-state";
import { Input } from "../components/ui/input";
import { Select } from "../components/ui/select";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "../components/ui/table";
import { api } from "../lib/api";
import { formatDate } from "../lib/constants";

export function InventoryPage() {
  const [items, setItems] = useState([]);
  const [products, setProducts] = useState([]);
  const [filters, setFilters] = useState({ productId: "", code: "", lotNumber: "", expirationTo: "" });
  const [error, setError] = useState("");

  useEffect(() => {
    loadLookups();
    loadItems();
  }, []);

  async function loadLookups() {
    try {
      setProducts(await api.get("/products/lookup"));
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function loadItems() {
    try {
      const query = new URLSearchParams();
      if (filters.productId) query.set("productId", filters.productId);
      if (filters.code) query.set("code", filters.code);
      if (filters.lotNumber) query.set("lotNumber", filters.lotNumber);
      if (filters.expirationTo) query.set("expirationTo", filters.expirationTo);
      const path = query.toString() ? `/inventory-lots?${query.toString()}` : "/inventory-lots";
      setItems(await api.get(path));
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  return (
    <Card>
      <CardHeader><CardTitle>Inventario por lotes</CardTitle></CardHeader>
      <CardContent className="grid gap-5">
        <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-5">
          <Select value={filters.productId} onChange={(event) => setFilters({ ...filters, productId: event.target.value })}>
            <option value="">Todos los productos</option>
            {products.map((item) => (
              <option key={item.id} value={item.id}>{item.name}</option>
            ))}
          </Select>
          <Input placeholder="Código de producto" value={filters.code} onChange={(event) => setFilters({ ...filters, code: event.target.value })} />
          <Input placeholder="Número de lote" value={filters.lotNumber} onChange={(event) => setFilters({ ...filters, lotNumber: event.target.value })} />
          <Input type="date" value={filters.expirationTo} onChange={(event) => setFilters({ ...filters, expirationTo: event.target.value })} />
          <Button onClick={loadItems}>Buscar</Button>
        </div>

        {error ? <p className="rounded-2xl bg-destructive/10 px-4 py-3 text-sm text-destructive">{error}</p> : null}

        {items.length ? (
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Producto</TableHead>
                <TableHead>Lote</TableHead>
                <TableHead>Proveedor</TableHead>
                <TableHead>Disponible</TableHead>
                <TableHead>Producción</TableHead>
                <TableHead>Vencimiento</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {items.map((item) => (
                <TableRow key={item.id}>
                  <TableCell>
                    <p className="font-medium">{item.productCode}</p>
                    <p className="table-cell-muted">{item.productName}</p>
                  </TableCell>
                  <TableCell>{item.lotNumber}</TableCell>
                  <TableCell>{item.supplierName}</TableCell>
                  <TableCell><Badge tone={item.quantityAvailable > 0 ? "success" : "warning"}>{item.quantityAvailable}</Badge></TableCell>
                  <TableCell>{formatDate(item.productionDate)}</TableCell>
                  <TableCell>{formatDate(item.expirationDate)}</TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        ) : (
          <EmptyState title="Sin lotes disponibles" description="Los lotes se crean automáticamente al registrar entradas de stock." />
        )}
      </CardContent>
    </Card>
  );
}
