import { useEffect, useMemo, useState } from "react";
import { Button } from "../components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "../components/ui/card";
import { EmptyState } from "../components/ui/empty-state";
import { Input } from "../components/ui/input";
import { Select } from "../components/ui/select";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "../components/ui/table";
import { api } from "../lib/api";
import { formatCurrency, formatDateTime } from "../lib/constants";

const today = new Date().toISOString().slice(0, 10);

const initialForm = {
  productId: "",
  inventoryLotId: "",
  quantityOut: "",
  unitOfMeasureId: "",
  customerName: "",
  paymentTypeId: "",
  amountReceived: "",
  exitDate: today,
};

export function ExitsPage() {
  const [items, setItems] = useState([]);
  const [products, setProducts] = useState([]);
  const [paymentTypes, setPaymentTypes] = useState([]);
  const [availableLots, setAvailableLots] = useState([]);
  const [filters, setFilters] = useState({ from: "", to: "", productId: "", paymentTypeId: "" });
  const [form, setForm] = useState(initialForm);
  const [error, setError] = useState("");

  const selectedProduct = useMemo(() => products.find((item) => String(item.id) === String(form.productId)), [products, form.productId]);
  const selectedLot = useMemo(() => availableLots.find((item) => String(item.id) === String(form.inventoryLotId)), [availableLots, form.inventoryLotId]);

  useEffect(() => {
    loadLookups();
    loadItems();
  }, []);

  useEffect(() => {
    if (!form.productId) {
      setAvailableLots([]);
      setForm((current) => ({ ...current, inventoryLotId: "", unitOfMeasureId: "" }));
      return;
    }

    loadLots(form.productId);
  }, [form.productId]);

  useEffect(() => {
    setForm((current) => ({
      ...current,
      unitOfMeasureId: selectedProduct ? String(selectedProduct.unitOfMeasureId) : "",
    }));
  }, [selectedProduct]);

  async function loadLookups() {
    try {
      const [productItems, paymentTypeItems] = await Promise.all([
        api.get("/products"),
        api.get("/payment-types/lookup"),
      ]);
      setProducts(productItems);
      setPaymentTypes(paymentTypeItems);
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function loadLots(productId) {
    try {
      const result = await api.get(`/inventory-lots/available?productId=${productId}`);
      setAvailableLots(result);
      if (result.length === 0) {
        setForm((current) => ({ ...current, inventoryLotId: "" }));
      }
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
      if (filters.paymentTypeId) query.set("paymentTypeId", filters.paymentTypeId);
      const path = query.toString() ? `/stock-exits?${query.toString()}` : "/stock-exits";
      setItems(await api.get(path));
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setError("");

    try {
      const resolvedUnitOfMeasureId = Number(selectedProduct?.unitOfMeasureId || form.unitOfMeasureId);

      await api.post("/stock-exits", {
        productId: Number(form.productId),
        inventoryLotId: Number(form.inventoryLotId),
        quantityOut: Number(form.quantityOut),
        unitOfMeasureId: resolvedUnitOfMeasureId,
        customerName: form.customerName,
        paymentTypeId: Number(form.paymentTypeId),
        amountReceived: Number(form.amountReceived),
        exitDate: form.exitDate,
      });

      setForm(initialForm);
      setAvailableLots([]);
      await loadItems();
      await loadLookups();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  return (
    <div className="grid gap-6 xl:grid-cols-[1.55fr_0.9fr]">
      <Card>
        <CardHeader><CardTitle>Salidas y ventas</CardTitle></CardHeader>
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
            <Select value={filters.paymentTypeId} onChange={(event) => setFilters({ ...filters, paymentTypeId: event.target.value })}>
              <option value="">Todos los tipos de pago</option>
              {paymentTypes.map((item) => (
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
                  <TableHead>Cliente</TableHead>
                  <TableHead>Pago</TableHead>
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
                    <TableCell>{item.quantityOut} {item.unitOfMeasureName}</TableCell>
                    <TableCell>{item.customerName}</TableCell>
                    <TableCell>
                      <p>{item.paymentTypeName}</p>
                      <p className="table-cell-muted">{formatCurrency(item.amountReceived)}</p>
                      <p className="table-cell-muted">{formatDateTime(item.exitDate)}</p>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          ) : (
            <EmptyState title="Sin salidas registradas" description="Selecciona un producto y un lote disponible para registrar la venta." />
          )}
        </CardContent>
      </Card>

      <Card>
        <CardHeader><CardTitle>Nueva salida</CardTitle></CardHeader>
        <CardContent>
          <form className="grid gap-4" onSubmit={handleSubmit}>
            <Select value={form.productId} onChange={(event) => setForm({ ...form, productId: event.target.value, inventoryLotId: "" })} required>
              <option value="">Selecciona producto</option>
              {products.filter((item) => item.status === 1).map((item) => (
                <option key={item.id} value={item.id}>{item.code} - {item.name}</option>
              ))}
            </Select>
            {selectedProduct ? (
              <div className="rounded-3xl bg-secondary/60 p-4 text-sm text-muted-foreground">
                <p className="font-semibold text-foreground">{selectedProduct.name}</p>
                <p>Proveedor: {selectedProduct.supplierName}</p>
                <p>Unidad base: {selectedProduct.unitOfMeasureName}</p>
              </div>
            ) : null}
            <Select value={form.inventoryLotId} onChange={(event) => setForm({ ...form, inventoryLotId: event.target.value })} required>
              <option value="">Selecciona lote disponible</option>
              {availableLots.map((item) => (
                <option key={item.id} value={item.id}>{item.lotNumber} - disponible {item.quantityAvailable}</option>
              ))}
            </Select>
            {selectedLot ? <p className="rounded-2xl bg-secondary/50 px-4 py-3 text-sm text-muted-foreground">Disponible en lote: <span className="font-medium text-foreground">{selectedLot.quantityAvailable}</span></p> : null}
            <Input type="number" min="1" step="0.01" placeholder="Cantidad de salida" value={form.quantityOut} onChange={(event) => setForm({ ...form, quantityOut: event.target.value })} required />
            <Input placeholder="Nombre del cliente" value={form.customerName} onChange={(event) => setForm({ ...form, customerName: event.target.value })} required />
            <Select value={form.paymentTypeId} onChange={(event) => setForm({ ...form, paymentTypeId: event.target.value })} required>
              <option value="">Tipo de pago</option>
              {paymentTypes.map((item) => (
                <option key={item.id} value={item.id}>{item.name}</option>
              ))}
            </Select>
            <Input type="number" min="0.01" step="0.01" placeholder="Monto recibido" value={form.amountReceived} onChange={(event) => setForm({ ...form, amountReceived: event.target.value })} required />
            <Input type="date" value={form.exitDate} onChange={(event) => setForm({ ...form, exitDate: event.target.value })} required />
            {error ? <p className="rounded-2xl bg-destructive/10 px-4 py-3 text-sm text-destructive">{error}</p> : null}
            <Button type="submit">Registrar salida</Button>
          </form>
        </CardContent>
      </Card>
    </div>
  );
}
