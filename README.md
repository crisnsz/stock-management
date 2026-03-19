# Stock Management

Aplicacion web MVP para gestion de inventario, entradas, salidas y catalogos basicos.

El repositorio es un monorepo con frontend y backend en el mismo proyecto:

- `backend/`: API en ASP.NET Core con Entity Framework Core y SQLite
- `frontend/`: SPA en React + Vite

## Stack

- Backend: .NET 10 + ASP.NET Core Minimal API
- Frontend: React 19 + Vite
- Estilos: Tailwind CSS
- Base de datos: SQLite
- Contenedores: Docker + Docker Compose

## Estructura

```text
.
|-- backend/
|   |-- StockManagement.Api/
|   |-- StockManagement.Application/
|   |-- StockManagement.Domain/
|   `-- StockManagement.Infrastructure/
|-- frontend/
|   |-- src/
|   |-- package.json
|   `-- vite.config.js
|-- docker-compose.yml
`-- README.md
```

## Funcionalidades

- Inicio de sesion con usuarios demo
- Dashboard con resumen general
- Gestion de proveedores
- Gestion de unidades de medida
- Gestion de tipos de pago
- Gestion de usuarios
- Gestion de productos
- Control de inventario por lotes
- Registro de entradas y salidas de stock

## Reglas principales

- El backend crea la base de datos SQLite dentro de `backend/StockManagement.Api/Data/`
- Las migraciones se aplican automaticamente al iniciar la API
- El inventario se controla por lotes
- Una salida no puede exceder el stock disponible
- La fecha de vencimiento no puede ser menor a la fecha de produccion
- Los productos pueden deshabilitarse sin eliminarlos fisicamente

## Credenciales demo

- Usuario: `admin`
- Password: `admin123`

- Usuario: `ventas`
- Password: `ventas123`

## Ejecucion local

### Requisitos

- .NET SDK 10
- Node.js 22+
- npm

### Backend

```powershell
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1'
$env:DOTNET_CLI_HOME="$PWD/.dotnet"
dotnet restore backend/StockManagement.Api/StockManagement.Api.csproj
dotnet build backend/StockManagement.Api/StockManagement.Api.csproj
dotnet run --project backend/StockManagement.Api/StockManagement.Api.csproj
```

URL esperada:

- `http://localhost:5084` o la URL mostrada por `dotnet run`

### Frontend

```powershell
Set-Location frontend
npm install
npm run dev
```

Variable opcional para apuntar al backend:

```powershell
$env:VITE_API_BASE_URL='http://localhost:5084/api'
```

URL esperada:

- `http://localhost:5173`

## Ejecucion con Docker

```powershell
docker compose up --build
```

Puertos por defecto:

- Frontend: `http://localhost:4173`
- Backend: `http://localhost:5090`

Si necesitas otros puertos:

```powershell
$env:BACKEND_PORT='15090'
$env:FRONTEND_PORT='14173'
$env:FRONTEND_API_BASE_URL='http://localhost:15090/api'
docker compose up --build
```

## Modulos del backend

- `StockManagement.Domain`: entidades y enums
- `StockManagement.Application`: modelos de entrada y salida
- `StockManagement.Infrastructure`: `DbContext`, configuracion EF Core, servicios y migraciones
- `StockManagement.Api`: endpoints, configuracion de arranque y middleware de sesion simple

## Modulos del frontend

- `src/pages`: vistas principales del sistema
- `src/components`: layout y componentes UI reutilizables
- `src/lib`: cliente API, autenticacion y utilidades

## Endpoints principales

- `POST /api/auth/login`
- `GET /api/dashboard/summary`
- `GET|POST|PUT /api/suppliers`
- `GET|POST|PUT /api/units-of-measure`
- `GET|POST|PUT /api/payment-types`
- `GET|POST|PUT /api/users`
- `GET|POST|PUT|DELETE /api/products`
- `GET /api/inventory-lots`
- `GET|POST /api/stock-entries`
- `GET|POST /api/stock-exits`

El frontend envia el contexto de sesion por headers:

- `X-User-Id`
- `X-Username`

## Base de datos

La aplicacion usa SQLite y, para desarrollo local, el archivo se guarda dentro del proyecto backend en:

`backend/StockManagement.Api/Data/stock-management.db`

Ese archivo puede versionarse o ignorarse segun el flujo de trabajo del equipo.

## Estado del proyecto

Este proyecto esta planteado como MVP. No incluye todavia:

- autenticacion avanzada
- roles y permisos completos
- facturacion
- multi-almacen
- reporteria avanzada
