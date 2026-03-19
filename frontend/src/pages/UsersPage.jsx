import { useEffect, useState } from "react";
import { Badge } from "../components/ui/badge";
import { Button } from "../components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "../components/ui/card";
import { EmptyState } from "../components/ui/empty-state";
import { Input } from "../components/ui/input";
import { Select } from "../components/ui/select";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "../components/ui/table";
import { api } from "../lib/api";
import { getStatusLabel, userStatusOptions } from "../lib/constants";

const initialForm = { dni: "", username: "", firstName: "", lastName: "", password: "", status: 1 };

export function UsersPage() {
  const [items, setItems] = useState([]);
  const [filters, setFilters] = useState({ username: "", status: "" });
  const [form, setForm] = useState(initialForm);
  const [editingId, setEditingId] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    loadItems();
  }, []);

  async function loadItems() {
    try {
      const query = new URLSearchParams();
      if (filters.username) query.set("username", filters.username);
      if (filters.status) query.set("status", filters.status);
      const path = query.toString() ? `/users?${query.toString()}` : "/users";
      setItems(await api.get(path));
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setError("");

    try {
      const payload = { ...form, status: Number(form.status) };
      if (editingId) {
        await api.put(`/users/${editingId}`, payload);
      } else {
        await api.post("/users", payload);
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
      dni: item.dni,
      username: item.username,
      firstName: item.firstName,
      lastName: item.lastName,
      password: "",
      status: item.status,
    });
  }

  return (
    <div className="grid gap-6 xl:grid-cols-[1.4fr_0.85fr]">
      <Card>
        <CardHeader><CardTitle>Usuarios</CardTitle></CardHeader>
        <CardContent className="grid gap-5">
          <div className="grid gap-3 md:grid-cols-[1.2fr_0.8fr_auto]">
            <Input placeholder="Buscar por usuario" value={filters.username} onChange={(event) => setFilters({ ...filters, username: event.target.value })} />
            <Select value={filters.status} onChange={(event) => setFilters({ ...filters, status: event.target.value })}>
              <option value="">Todos los estados</option>
              {userStatusOptions.map((option) => (
                <option key={option.value} value={option.value}>{option.label}</option>
              ))}
            </Select>
            <Button onClick={loadItems}>Buscar</Button>
          </div>

          {items.length ? (
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Usuario</TableHead>
                  <TableHead>DNI</TableHead>
                  <TableHead>Nombre</TableHead>
                  <TableHead>Estado</TableHead>
                  <TableHead>Acciones</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {items.map((item) => (
                  <TableRow key={item.id}>
                    <TableCell>
                      <p className="font-medium">@{item.username}</p>
                    </TableCell>
                    <TableCell>{item.dni}</TableCell>
                    <TableCell>{item.fullName}</TableCell>
                    <TableCell><Badge tone={item.status === 1 ? "success" : "warning"}>{getStatusLabel(userStatusOptions, item.status)}</Badge></TableCell>
                    <TableCell><Button variant="ghost" size="sm" onClick={() => startEdit(item)}>Editar</Button></TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          ) : (
            <EmptyState title="Sin usuarios" description="Crea usuarios activos para permitir el acceso al sistema." />
          )}
        </CardContent>
      </Card>

      <Card>
        <CardHeader><CardTitle>{editingId ? "Editar usuario" : "Nuevo usuario"}</CardTitle></CardHeader>
        <CardContent>
          <form className="grid gap-4" onSubmit={handleSubmit}>
            <Input placeholder="DNI" value={form.dni} onChange={(event) => setForm({ ...form, dni: event.target.value })} required />
            <Input placeholder="Usuario" value={form.username} onChange={(event) => setForm({ ...form, username: event.target.value })} required />
            <Input placeholder="Nombre" value={form.firstName} onChange={(event) => setForm({ ...form, firstName: event.target.value })} required />
            <Input placeholder="Apellido" value={form.lastName} onChange={(event) => setForm({ ...form, lastName: event.target.value })} required />
            <Input type="password" placeholder={editingId ? "Nueva contraseña" : "Contraseña"} value={form.password} onChange={(event) => setForm({ ...form, password: event.target.value })} required={!editingId} />
            <Select value={form.status} onChange={(event) => setForm({ ...form, status: Number(event.target.value) })}>
              {userStatusOptions.map((option) => (
                <option key={option.value} value={option.value}>{option.label}</option>
              ))}
            </Select>
            {error ? <p className="rounded-2xl bg-destructive/10 px-4 py-3 text-sm text-destructive">{error}</p> : null}
            <div className="flex gap-3">
              <Button type="submit">{editingId ? "Guardar cambios" : "Crear usuario"}</Button>
              <Button type="button" variant="outline" onClick={() => { setEditingId(null); setForm(initialForm); }}>Limpiar</Button>
            </div>
          </form>
        </CardContent>
      </Card>
    </div>
  );
}
