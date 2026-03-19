import { useEffect, useState } from "react";
import { Badge } from "../components/ui/badge";
import { Button } from "../components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "../components/ui/card";
import { EmptyState } from "../components/ui/empty-state";
import { Input } from "../components/ui/input";
import { Select } from "../components/ui/select";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "../components/ui/table";
import { api } from "../lib/api";
import { getStatusLabel, supplierStatusOptions } from "../lib/constants";

const initialForm = { name: "", code: "", contactName: "", phone: "", email: "", status: 1 };

export function SuppliersPage() {
  const [items, setItems] = useState([]);
  const [filters, setFilters] = useState({ name: "", status: "" });
  const [form, setForm] = useState(initialForm);
  const [editingId, setEditingId] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    loadItems();
  }, []);

  async function loadItems() {
    try {
      const query = new URLSearchParams();
      if (filters.name) query.set("name", filters.name);
      if (filters.status) query.set("status", filters.status);
      const path = query.toString() ? `/suppliers?${query.toString()}` : "/suppliers";
      setItems(await api.get(path));
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setError("");

    try {
      if (editingId) {
        await api.put(`/suppliers/${editingId}`, { ...form, status: Number(form.status) });
      } else {
        await api.post("/suppliers", { ...form, status: Number(form.status) });
      }

      setForm(initialForm);
      setEditingId(null);
      await loadItems();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  function startEdit(item) {
    setEditingId(item.id);
    setForm({
      name: item.name,
      code: item.code,
      contactName: item.contactName || "",
      phone: item.phone || "",
      email: item.email || "",
      status: item.status,
    });
  }

  return (
    <div className="grid gap-6 xl:grid-cols-[1.4fr_0.85fr]">
      <Card>
        <CardHeader>
          <CardTitle>Proveedores</CardTitle>
        </CardHeader>
        <CardContent className="grid gap-5">
          <div className="grid gap-3 md:grid-cols-[1.2fr_0.8fr_auto]">
            <Input placeholder="Buscar por nombre" value={filters.name} onChange={(event) => setFilters({ ...filters, name: event.target.value })} />
            <Select value={filters.status} onChange={(event) => setFilters({ ...filters, status: event.target.value })}>
              <option value="">Todos los estados</option>
              {supplierStatusOptions.map((option) => (
                <option key={option.value} value={option.value}>{option.label}</option>
              ))}
            </Select>
            <Button onClick={loadItems}>Buscar</Button>
          </div>

          {items.length ? (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Proveedor</TableHead>
                  <TableHead>Clave</TableHead>
                  <TableHead>Contacto</TableHead>
                  <TableHead>Estado</TableHead>
                  <TableHead>Acciones</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {items.map((item) => (
                  <TableRow key={item.id}>
                    <TableCell>
                      <p className="font-medium">{item.name}</p>
                      <p className="table-cell-muted">{item.email || "Sin correo"}</p>
                    </TableCell>
                    <TableCell>{item.code}</TableCell>
                    <TableCell>
                      <p>{item.contactName || "Sin contacto"}</p>
                      <p className="table-cell-muted">{item.phone || "Sin teléfono"}</p>
                    </TableCell>
                    <TableCell>
                      <Badge tone={item.status === 1 ? "success" : "warning"}>{getStatusLabel(supplierStatusOptions, item.status)}</Badge>
                    </TableCell>
                    <TableCell>
                      <Button variant="ghost" size="sm" onClick={() => startEdit(item)}>Editar</Button>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          ) : (
            <EmptyState title="Sin proveedores" description="Agrega proveedores activos para poder registrar productos." />
          )}
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>{editingId ? "Editar proveedor" : "Nuevo proveedor"}</CardTitle>
        </CardHeader>
        <CardContent>
          <form className="grid gap-4" onSubmit={handleSubmit}>
            <Input placeholder="Nombre" value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} required />
            <Input placeholder="Clave corta" value={form.code} onChange={(event) => setForm({ ...form, code: event.target.value })} required />
            <Input placeholder="Persona de contacto" value={form.contactName} onChange={(event) => setForm({ ...form, contactName: event.target.value })} />
            <Input placeholder="Teléfono" value={form.phone} onChange={(event) => setForm({ ...form, phone: event.target.value })} />
            <Input placeholder="Correo" value={form.email} onChange={(event) => setForm({ ...form, email: event.target.value })} />
            <Select value={form.status} onChange={(event) => setForm({ ...form, status: Number(event.target.value) })}>
              {supplierStatusOptions.map((option) => (
                <option key={option.value} value={option.value}>{option.label}</option>
              ))}
            </Select>

            {error ? <p className="rounded-2xl bg-destructive/10 px-4 py-3 text-sm text-destructive">{error}</p> : null}

            <div className="flex gap-3">
              <Button type="submit">{editingId ? "Guardar cambios" : "Crear proveedor"}</Button>
              <Button type="button" variant="outline" onClick={() => { setEditingId(null); setForm(initialForm); }}>Limpiar</Button>
            </div>
          </form>
        </CardContent>
      </Card>
    </div>
  );
}
