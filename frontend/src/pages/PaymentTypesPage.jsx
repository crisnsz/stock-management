import { useEffect, useState } from "react";
import { Badge } from "../components/ui/badge";
import { Button } from "../components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "../components/ui/card";
import { EmptyState } from "../components/ui/empty-state";
import { Input } from "../components/ui/input";
import { Select } from "../components/ui/select";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "../components/ui/table";
import { Textarea } from "../components/ui/textarea";
import { api } from "../lib/api";

const initialForm = { name: "", code: "", description: "", isActive: true };

export function PaymentTypesPage() {
  const [items, setItems] = useState([]);
  const [form, setForm] = useState(initialForm);
  const [editingId, setEditingId] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    loadItems();
  }, []);

  async function loadItems() {
    try {
      setItems(await api.get("/payment-types"));
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setError("");

    try {
      if (editingId) {
        await api.put(`/payment-types/${editingId}`, form);
      } else {
        await api.post("/payment-types", form);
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
    setForm({ name: item.name, code: item.code, description: item.description || "", isActive: item.isActive });
  }

  return (
    <div className="grid gap-6 xl:grid-cols-[1.4fr_0.85fr]">
      <Card>
        <CardHeader><CardTitle>Tipos de pago</CardTitle></CardHeader>
        <CardContent>
          {items.length ? (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Nombre</TableHead>
                  <TableHead>Código</TableHead>
                  <TableHead>Descripción</TableHead>
                  <TableHead>Estado</TableHead>
                  <TableHead>Acciones</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {items.map((item) => (
                  <TableRow key={item.id}>
                    <TableCell className="font-medium">{item.name}</TableCell>
                    <TableCell>{item.code}</TableCell>
                    <TableCell>{item.description || "Sin descripción"}</TableCell>
                    <TableCell><Badge tone={item.isActive ? "success" : "warning"}>{item.isActive ? "Activo" : "Inactivo"}</Badge></TableCell>
                    <TableCell><Button variant="ghost" size="sm" onClick={() => startEdit(item)}>Editar</Button></TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          ) : (
            <EmptyState title="Sin tipos de pago" description="Agrega opciones como efectivo, tarjeta o transferencia." />
          )}
        </CardContent>
      </Card>

      <Card>
        <CardHeader><CardTitle>{editingId ? "Editar tipo de pago" : "Nuevo tipo de pago"}</CardTitle></CardHeader>
        <CardContent>
          <form className="grid gap-4" onSubmit={handleSubmit}>
            <Input placeholder="Nombre" value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} required />
            <Input placeholder="Código" value={form.code} onChange={(event) => setForm({ ...form, code: event.target.value })} required />
            <Textarea placeholder="Descripción" value={form.description} onChange={(event) => setForm({ ...form, description: event.target.value })} />
            <Select value={String(form.isActive)} onChange={(event) => setForm({ ...form, isActive: event.target.value === "true" })}>
              <option value="true">Activo</option>
              <option value="false">Inactivo</option>
            </Select>
            {error ? <p className="rounded-2xl bg-destructive/10 px-4 py-3 text-sm text-destructive">{error}</p> : null}
            <div className="flex gap-3">
              <Button type="submit">{editingId ? "Guardar cambios" : "Crear tipo de pago"}</Button>
              <Button type="button" variant="outline" onClick={() => { setEditingId(null); setForm(initialForm); }}>Limpiar</Button>
            </div>
          </form>
        </CardContent>
      </Card>
    </div>
  );
}
