import { useEffect, useMemo, useState } from "react";
import { Button } from "../components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "../components/ui/card";
import { EmptyState } from "../components/ui/empty-state";
import { Input } from "../components/ui/input";
import { Select } from "../components/ui/select";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "../components/ui/table";
import { api } from "../lib/api";
import { formatDate, formatDateTime } from "../lib/constants";

const today = new Date().toISOString().slice(0, 10);

const initialForm = {
  productCode: "",
  quantityReceived: "",
  unitOfMeasureId: "",
  supplierId: "",
  supplierContactPerson: "",
  entryDate: today,
  productionDate: today,
  expirationDate: today,
  lotNumber: "",
};

export function EntriesPage() {
  const [items, setItems] = useState([]);
  const [products, setProducts] = useState([]);
  const [suppliers, setSuppliers] = useState([]);
  const [units, setUnits] = useState([]);
  const [filters, setFilters] = useState({ from: "", to: "", productId: "", supplierId: "" });
  const [form, setForm] = useState(initialForm);
  const [error, setError] = useState("");

  const selectedProduct = useMemo(
    () => products.find((item) => item.code === form.productCode.trim()),
    [products, form.productCode]
  );

  useEffect(() => {
    loadLookups();
    loadItems();
  }, []);

  useEffect(() => {
    if (!selectedProduct) return;
    setForm((current) => ({
      ...current,
      supplierId: String(selectedProduct.supplierId),
      unitOfMeasureId: String(selectedProduct.unitOfMeasureId),
    }));
  }, [selectedProduct]);

  async function loadLookups() {
    try {
      const [productItems, supplierItems, unitItems] = await Promise.all([
        api.get("/products"),
        api.get("/suppliers/lookup"),
        api.get("/units-of-measure/lookup"),
      ]);
      setProducts(productItems);
      setSuppliers(supplierItems);
      setUnits(unitItems);
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function loadItems() {
    try {
      const query = new URLSearchParams();
      if (filters.from) query.set("from", filters.from);
      if (filters.to) query.set("to", filters.to);
      if (filters.productId) query.set("productId", filters.productId);
      if (filters.supplierId) query.set("supplierId", filters.supplierId);
      const path = query.toString() ? `/stock-entries?${query.toString()}` : "/stock-entries";
      setItems(await api.get(path));
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setError("");

    try {
      await api.post("/stock-entries", {
        productCode: form.productCode.trim(),
        quantityReceived: Number(form.quantityReceived),
        unitOfMeasureId: Number(form.unitOfMeasureId),
        supplierId: Number(form.supplierId),
        supplierContactPerson: form.supplierContactPerson,
        entryDate: form.entryDate,
        productionDate: form.productionDate,
        expirationDate: form.expirationDate,
        lotNumber: form.lotNumber,
      });

      setForm(initialForm);
      await loadItems();
      await loadLookups();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  return (
    <div className="grid gap-6 xl:grid-cols-[1.55fr_0.9fr]">
      <Card>
        <CardHeader><CardTitle>Entradas de stock</CardTitle></CardHeader>
        <CardContent className="grid gap-5">
          <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-5">
            <Input type="date" value={filters.from} onChange={(event) => setFilters({ ...filters, from: event.target.value })} />
            <Input type="date" value={filters.to} onChange={(event) => setFilters({ ...filters, to: event.target.value })} />
            <Select value={filters.productId} onChange={(event) => setFilters({ ...filters, productId: event.target.value })}>
              <option value="">Todos los productos</option>
              {products.map((item) => (
                <option key={item.id} value={item.id}>{item.code} - {item.name}</option>
              ))}
            </Select>
            <Select value={filters.supplierId} onChange={(event) => setFilters({ ...filters, supplierId: event.target.value })}>
              <option value="">Todos los proveedores</option>
              {suppliers.map((item) => (
                <option key={item.id} value={item.id}>{item.name}</option>
              ))}
            </Select>
            <Button onClick={loadItems}>Buscar</Button>
          </div>

          {items.length ? (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Producto</TableHead>
                  <TableHead>Lote</TableHead>
                  <TableHead>Cantidad</TableHead>
                  <TableHead>Proveedor</TableHead>
                  <TableHead>Fechas</TableHead>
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
                    <TableCell>{item.quantityReceived} {item.unitOfMeasureName}</TableCell>
                    <TableCell>
                      <p>{item.supplierName}</p>
                      <p className="table-cell-muted">{item.supplierContactPerson || "Sin contacto"}</p>
                    </TableCell>
                    <TableCell>
                      <p className="table-cell-muted">Entrada: {formatDateTime(item.entryDate)}</p>
                      <p className="table-cell-muted">Producción: {formatDate(item.productionDate)}</p>
                      <p className="table-cell-muted">Vence: {formatDate(item.expirationDate)}</p>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          ) : (
            <EmptyState title="Sin entradas registradas" description="Busca un producto por código y registra su ingreso para crear el lote." />
          )}
        </CardContent>
      </Card>

      <Card>
        <CardHeader><CardTitle>Nueva entrada</CardTitle></CardHeader>
        <CardContent>
          <form className="grid gap-4" onSubmit={handleSubmit}>
            <Input placeholder="Código del producto" value={form.productCode} onChange={(event) => setForm({ ...form, productCode: event.target.value })} required />
            {selectedProduct ? (
              <div className="rounded-3xl bg-secondary/60 p-4 text-sm text-muted-foreground">
                <p className="font-semibold text-foreground">{selectedProduct.name}</p>
                <p>Proveedor asignado: {selectedProduct.supplierName}</p>
                <p>Unidad: {selectedProduct.unitOfMeasureName}</p>
              </div>
            ) : (
              <p className="rounded-3xl bg-secondary/40 p-4 text-sm text-muted-foreground">Busca un producto con su código exacto, por ejemplo <span className="font-medium text-foreground">1-1</span>.</p>
            )}
            <Input type="number" min="1" step="0.01" placeholder="Cantidad recibida" value={form.quantityReceived} onChange={(event) => setForm({ ...form, quantityReceived: event.target.value })} required />
            <Select value={form.unitOfMeasureId} onChange={(event) => setForm({ ...form, unitOfMeasureId: event.target.value })} required>
              <option value="">Unidad de medida</option>
              {units.map((item) => (
                <option key={item.id} value={item.id}>{item.name}</option>
              ))}
            </Select>
            <Select value={form.supplierId} onChange={(event) => setForm({ ...form, supplierId: event.target.value })} required>
              <option value="">Proveedor</option>
              {suppliers.map((item) => (
                <option key={item.id} value={item.id}>{item.name}</option>
              ))}
            </Select>
            <Input placeholder="Contacto del proveedor" value={form.supplierContactPerson} onChange={(event) => setForm({ ...form, supplierContactPerson: event.target.value })} />
            <Input type="date" value={form.entryDate} onChange={(event) => setForm({ ...form, entryDate: event.target.value })} required />
            <Input type="date" value={form.productionDate} onChange={(event) => setForm({ ...form, productionDate: event.target.value })} required />
            <Input type="date" value={form.expirationDate} onChange={(event) => setForm({ ...form, expirationDate: event.target.value })} required />
            <Input placeholder="Número de lote opcional" value={form.lotNumber} onChange={(event) => setForm({ ...form, lotNumber: event.target.value })} />
            {error ? <p className="rounded-2xl bg-destructive/10 px-4 py-3 text-sm text-destructive">{error}</p> : null}
            <Button type="submit">Registrar entrada</Button>
          </form>
        </CardContent>
      </Card>
    </div>
  );
}
