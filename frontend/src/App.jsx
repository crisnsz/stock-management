import { createContext, useContext, useMemo, useState } from "react";
import { BrowserRouter, Navigate, Route, Routes } from "react-router-dom";
import { AppShell } from "./components/layout/AppShell";
import { ProtectedRoute } from "./components/layout/ProtectedRoute";
import { clearStoredSession, getStoredSession, setStoredSession } from "./lib/auth";
import { DashboardPage } from "./pages/DashboardPage";
import { EntriesPage } from "./pages/EntriesPage";
import { ExitsPage } from "./pages/ExitsPage";
import { InventoryPage } from "./pages/InventoryPage";
import { LoginPage } from "./pages/LoginPage";
import { PaymentTypesPage } from "./pages/PaymentTypesPage";
import { ProductsPage } from "./pages/ProductsPage";
import { SuppliersPage } from "./pages/SuppliersPage";
import { UnitsPage } from "./pages/UnitsPage";
import { UsersPage } from "./pages/UsersPage";

const SessionContext = createContext(null);

export function useSession() {
  return useContext(SessionContext);
}

export default function App() {
  const [session, setSession] = useState(getStoredSession());

  const value = useMemo(
    () => ({
      session,
      login(nextSession) {
        setStoredSession(nextSession);
        setSession(nextSession);
      },
      logout() {
        clearStoredSession();
        setSession(null);
      },
    }),
    [session]
  );

  return (
    <SessionContext.Provider value={value}>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<LoginPage />} />
          <Route element={<ProtectedRoute session={session} />}>
            <Route element={<AppShell session={session} onLogout={value.logout} />}>
              <Route path="/" element={<DashboardPage />} />
              <Route path="/suppliers" element={<SuppliersPage />} />
              <Route path="/units" element={<UnitsPage />} />
              <Route path="/payment-types" element={<PaymentTypesPage />} />
              <Route path="/users" element={<UsersPage />} />
              <Route path="/products" element={<ProductsPage />} />
              <Route path="/inventory" element={<InventoryPage />} />
              <Route path="/entries" element={<EntriesPage />} />
              <Route path="/exits" element={<ExitsPage />} />
            </Route>
          </Route>
          <Route path="*" element={<Navigate to={session ? "/" : "/login"} replace />} />
        </Routes>
      </BrowserRouter>
    </SessionContext.Provider>
  );
}
