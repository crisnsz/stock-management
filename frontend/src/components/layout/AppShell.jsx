import { Home, Package, Truck, Ruler, Users, Boxes, ArrowDownToLine, ArrowUpFromLine, CreditCard, LogOut } from "lucide-react";
import { NavLink, Outlet } from "react-router-dom";
import { Button } from "../ui/button";
import { cn } from "../../lib/utils";

const navigationItems = [
  { to: "/", label: "Panel", icon: Home },
  { to: "/products", label: "Productos", icon: Package },
  { to: "/suppliers", label: "Proveedores", icon: Truck },
  { to: "/units", label: "Unidades de medida", icon: Ruler },
  { to: "/users", label: "Usuarios", icon: Users },
  { to: "/inventory", label: "Inventario", icon: Boxes },
  { to: "/entries", label: "Entradas", icon: ArrowDownToLine },
  { to: "/exits", label: "Salidas", icon: ArrowUpFromLine },
  { to: "/payment-types", label: "Tipos de pago", icon: CreditCard },
];

export function AppShell({ session, onLogout }) {
  return (
    <div className="min-h-screen lg:grid lg:grid-cols-[280px_1fr]">
      <aside className="border-b border-border/70 bg-white/70 px-5 py-6 backdrop-blur-sm lg:min-h-screen lg:border-b-0 lg:border-r">
        <div className="flex items-center justify-between gap-4 lg:flex-col lg:items-stretch">
          <div>
            <p className="text-xs font-semibold uppercase tracking-[0.50em] text-primary">🏪</p>
            <h1 className="mt-2 text-2xl font-semibold">Gestión de inventario</h1>
            <p className="mt-2 text-sm text-muted-foreground">Control de productos, lotes y ventas.</p>
          </div>
          <Button variant="ghost" className="lg:hidden" onClick={onLogout}>
            <LogOut className="h-4 w-4" />
            Salir
          </Button>
        </div>

        <div className="mt-6 rounded-3xl bg-secondary/75 p-4">
          <p className="text-xs uppercase tracking-[0.2em] text-muted-foreground">Sesión activa</p>
          <p className="mt-2 font-semibold text-foreground">{session.fullName}</p>
          <p className="text-sm text-muted-foreground">@{session.username}</p>
        </div>

        <nav className="mt-6 grid gap-2">
          {navigationItems.map((item) => {
            const Icon = item.icon;

            return (
              <NavLink
                key={item.to}
                to={item.to}
                end={item.to === "/"}
                className={({ isActive }) =>
                  cn(
                    "flex items-center gap-3 rounded-2xl px-4 py-3 text-sm font-medium transition",
                    isActive ? "bg-primary text-primary-foreground shadow-soft" : "text-foreground hover:bg-secondary/80"
                  )
                }
              >
                <Icon className="h-4 w-4" />
                {item.label}
              </NavLink>
            );
          })}
        </nav>

        <Button variant="outline" className="mt-8 hidden w-full lg:inline-flex" onClick={onLogout}>
          <LogOut className="h-4 w-4" />
          Cerrar sesión
        </Button>
      </aside>

      <main className="px-4 py-6 sm:px-6 lg:px-8">
        <Outlet />
      </main>
    </div>
  );
}

