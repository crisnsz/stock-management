import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { Button } from "../components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "../components/ui/card";
import { Input } from "../components/ui/input";
import { api } from "../lib/api";
import { useSession } from "../App";

export function LoginPage() {
  const navigate = useNavigate();
  const { session, login } = useSession();
  const [form, setForm] = useState({ username: "admin", password: "admin123" });
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (session) {
      navigate("/");
    }
  }, [navigate, session]);

  async function handleSubmit(event) {
    event.preventDefault();
    setError("");
    setLoading(true);

    try {
      const result = await api.post("/auth/login", form);
      login(result);
      navigate("/");
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="flex min-h-screen items-center justify-center px-4 py-10">
      <div className="grid w-full max-w-5xl gap-6 lg:grid-cols-[1.15fr_0.85fr]">
        <div className="panel overflow-hidden p-8 sm:p-10">
          <span className="rounded-full bg-accent/10 px-4 py-2 text-xs font-semibold uppercase tracking-[0.25em] text-accent">
            Control de Inventario
          </span>
          <h1 className="mt-6 max-w-lg text-4xl font-semibold leading-tight text-foreground">
            Controla productos, lotes, entradas y salidas.
          </h1>
          {/* <p className="mt-4 max-w-xl text-base text-muted-foreground">
            Gestión de proveedores, productos, inventario por lote y ventas.
          </p> */}
          <div className="mt-8 grid gap-4 sm:grid-cols-3">
            <div className="rounded-3xl bg-white/85 p-4">
              <p className="text-sm text-muted-foreground">Producto</p>
              <p className="mt-2 text-xl font-semibold">Código automático</p>
            </div>
            <div className="rounded-3xl bg-white/85 p-4">
              <p className="text-sm text-muted-foreground">Inventario</p>
              <p className="mt-2 text-xl font-semibold">Trazabilidad por lote</p>
            </div>
            <div className="rounded-3xl bg-white/85 p-4">
              <p className="text-sm text-muted-foreground">Interfaz</p>
              <p className="mt-2 text-xl font-semibold">Amigable</p>
            </div>
          </div>
        </div>

        <Card className="border-white/70">
          <CardHeader>
            <CardTitle>Iniciar sesión</CardTitle>
            <CardDescription>Usa una cuenta demo para acceder al panel.</CardDescription>
          </CardHeader>
          <CardContent>
            <form className="grid gap-4" onSubmit={handleSubmit}>
              <label className="grid gap-2 text-sm">
                Usuario
                <Input value={form.username} onChange={(event) => setForm({ ...form, username: event.target.value })} placeholder="Ingresa tu usuario" />
              </label>
              <label className="grid gap-2 text-sm">
                Contraseña
                <Input type="password" value={form.password} onChange={(event) => setForm({ ...form, password: event.target.value })} placeholder="Ingresa tu contraseña" />
              </label>

              {error ? <p className="rounded-2xl bg-destructive/10 px-4 py-3 text-sm text-destructive">{error}</p> : null}

              <Button type="submit" disabled={loading}>
                {loading ? "Ingresando..." : "Entrar al sistema"}
              </Button>
            </form>

            <div className="mt-6 rounded-3xl bg-secondary/70 p-4 text-sm text-muted-foreground">
              <p className="font-semibold text-foreground">Credenciales de administrador</p>
              <p className="mt-2">Usuario: <span className="font-medium text-foreground">admin</span></p>
              <p>Contraseña: <span className="font-medium text-foreground">admin123</span></p>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}



