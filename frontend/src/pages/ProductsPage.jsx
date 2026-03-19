import { useEffect, useState } from "react";
import { Badge } from "../components/ui/badge";
import { Button } from "../components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "../components/ui/card";
import { EmptyState } from "../components/ui/empty-state";
import { Input } from "../components/ui/input";
import { Select } from "../components/ui/select";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "../components/ui/table";
import { api } from "../lib/api";

const initialForm = { name: "", supplierId: "", unitOfMeasureId: "", status: 1 };

function getProductStatusTone(status) {
  if (status === 1) return "success";
  if (status === 2) return "warning";
  return "info";
}

function getProductStatusLabel(status) {
  if (status === 1) return "Activo";
  if (status === 2) return "Deshabilitado";
  return "Descontinuado";
}

export function ProductsPage() {
  const [items, setItems] = useState([]);
  const [suppliers, setSuppliers] = useState([]);
  const [units, setUnits] = useState([]);
  const [statuses, setStatuses] = useState([]);
  const [filters, setFilters] = useState({ code: "", name: "", supplierId: "", status: "" });
  const [form, setForm] = useState(initialForm);
  const [editingId, setEditingId] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    loadLookups();
    loadItems();
  }, []);

  async function loadLookups() {
    try {
      const [supplierItems, unitItems, statusItems] = await Promise.all([
        api.get("/suppliers/lookup"),
        api.get("/units-of-measure/lookup"),
        api.get("/product-statuses"),
      ]);
      setSuppliers(supplierItems);
      setUnits(unitItems);
      setStatuses(statusItems);
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function loadItems() {
    try {
      const query = new URLSearchParams();
      if (filters.code) query.set("code", filters.code);
      if (filters.name) query.set("name", filters.name);
      if (filters.supplierId) query.set("supplierId", filters.supplierId);
      if (filters.status) query.set("status", filters.status);
      const path = query.toString() ? `/products?${query.toString()}` : "/products";
      setItems(await api.get(path));
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setError("");

    try {
      const payload = {
        name: form.name,
        supplierId: Number(form.supplierId),
        unitOfMeasureId: Number(form.unitOfMeasureId),
        status: Number(form.status),
      };

      if (editingId) {
        await api.put(`/products/${editingId}`, payload);
      } else {
        await api.post("/products", payload);
      }

      setForm(initialForm);
      setEditingId(null);
      await loadItems();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function disableItem(id) {
    const confirmed = window.confirm("¿Deseas deshabilitar este producto?");
    if (!confirmed) return;

    try {
      await api.delete(`/products/${id}`);
      await loadItems();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  function startEdit(item) {
    setEditingId(item.id);
    setForm({
      name: item.name,
      supplierId: String(item.supplierId),
      unitOfMeasureId: String(item.unitOfMeasureId),
      status: item.status,
    });
  }

  return (
    <div className="grid gap-6 xl:grid-cols-[1.55fr_0.9fr]">
      <Card>
        <CardHeader><CardTitle>Productos</CardTitle></CardHeader>
        <CardContent className="grid gap-5">
          <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-5">
            <Input placeholder="Código" value={filters.code} onChange={(event) => setFilters({ ...filters, code: event.target.value })} />
            <Input placeholder="Nombre" value={filters.name} onChange={(event) => setFilters({ ...filters, name: event.target.value })} />
            <Select value={filters.supplierId} onChange={(event) => setFilters({ ...filters, supplierId: event.target.value })}>
              <option value="">Todos los proveedores</option>
              {suppliers.map((item) => (
                <option key={item.id} value={item.id}>{item.name}</option>
              ))}
            </Select>
            <Select value={filters.status} onChange={(event) => setFilters({ ...filters, status: event.target.value })}>
              <option value="">Todos los estados</option>
              {statuses.map((item) => (
                <option key={item.id} value={item.id}>{item.displayName}</option>
              ))}
            </Select>
            <Button onClick={loadItems}>Buscar</Button>
          </div>

          {items.length ? (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Código</TableHead>
                  <TableHead>Nombre</TableHead>
                  <TableHead>Proveedor</TableHead>
                  <TableHead>Unidad</TableHead>
                  <TableHead>Estado</TableHead>
                  <TableHead>Acciones</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {items.map((item) => (
                  <TableRow key={item.id}>
                    <TableCell className="font-medium">{item.code}</TableCell>
                    <TableCell>{item.name}</TableCell>
                    <TableCell>{item.supplierName}</TableCell>
                    <TableCell>{item.unitOfMeasureName}</TableCell>
                    <TableCell><Badge tone={getProductStatusTone(item.status)}>{getProductStatusLabel(item.status)}</Badge></TableCell>
                    <TableCell className="space-x-2">
                      <Button variant="ghost" size="sm" onClick={() => startEdit(item)}>Editar</Button>
                      <Button variant="ghost" size="sm" onClick={() => disableItem(item.id)}>Deshabilitar</Button>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          ) : (
            <EmptyState title="Sin productos" description="Crea productos activos vinculados a proveedores y unidades de medida." />
          )}
        </CardContent>
      </Card>

      <Card>
        <CardHeader><CardTitle>{editingId ? "Editar producto" : "Nuevo producto"}</CardTitle></CardHeader>
        <CardContent>
          <form className="grid gap-4" onSubmit={handleSubmit}>
            <Input placeholder="Nombre" value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} required />
            <Select value={form.supplierId} onChange={(event) => setForm({ ...form, supplierId: event.target.value })} required>
              <option value="">Selecciona proveedor</option>
              {suppliers.map((item) => (
                <option key={item.id} value={item.id}>{item.name}</option>
              ))}
            </Select>
            <Select value={form.unitOfMeasureId} onChange={(event) => setForm({ ...form, unitOfMeasureId: event.target.value })} required>
              <option value="">Selecciona unidad</option>
              {units.map((item) => (
                <option key={item.id} value={item.id}>{item.name}</option>
              ))}
            </Select>
            <Select value={form.status} onChange={(event) => setForm({ ...form, status: Number(event.target.value) })}>
              {statuses.map((item) => (
                <option key={item.id} value={item.id}>{item.displayName}</option>
              ))}
            </Select>
            <p className="rounded-2xl bg-secondary/60 px-4 py-3 text-sm text-muted-foreground">
              El código se genera automáticamente con el formato <span className="font-medium text-foreground">[proveedor]-[producto]</span> después de crear el producto.
            </p>
            {error ? <p className="rounded-2xl bg-destructive/10 px-4 py-3 text-sm text-destructive">{error}</p> : null}
            <div className="flex gap-3">
              <Button type="submit">{editingId ? "Guardar cambios" : "Crear producto"}</Button>
              <Button type="button" variant="outline" onClick={() => { setEditingId(null); setForm(initialForm); }}>Limpiar</Button>
            </div>
          </form>
        </CardContent>
      </Card>
    </div>
  );
}
