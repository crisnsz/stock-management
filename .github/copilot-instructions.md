Create a complete MVP web application for inventory management with a basic sales flow.

The application is NOT a full ecommerce and NOT a full enterprise POS. It is an MVP focused on:
- product registration
- inventory lots
- stock entries
- stock exits as sales
- simple user login
- audit data
- a clean and presentable UI

## Core language rules
- Use English for all technical names:
  - solution name
  - project names
  - folder names
  - namespaces
  - classes
  - interfaces
  - variables
  - methods
  - DTOs
  - database name
  - table names
  - column names
  - enums
  - API endpoints
  - route names
- Use Spanish for the user interface:
  - labels
  - buttons
  - menus
  - navigation
  - placeholders
  - validation messages
  - modal texts
  - page titles
  - badges
  - notifications

## Required stack
- Backend: ASP.NET Core .NET 10 Web API
- Frontend: React with Vite
- UI: Tailwind CSS + shadcn/ui
- Database: SQLite
- ORM: Entity Framework Core
- Deployment: Docker + docker compose

## General architecture
Keep the architecture simple, clean, understandable, and easy to modify.
Do not overengineer.
Do not use microservices.
Do not create unnecessary abstractions.

Suggested structure:
- backend/
- frontend/
- docker-compose.yml
- README.md

For backend, use a clean but lightweight structure such as:
- Domain
- Application
- Infrastructure
- Api

If that feels too heavy for an MVP, simplify it while keeping code organized.

## Authentication and session
Implement a very simple login flow.

Requirements:
- Login only with username and password
- No real security hardening needed
- No JWT required unless absolutely necessary for a simple frontend-backend flow
- The frontend must store session information in localStorage
- When the user logs in, store at least:
  - user id
  - username
  - full name
  - any audit-related data needed
- Keep a simple login state based on localStorage
- On logout, clear localStorage session data
- If session data is missing, consider that no session is active
- Protect private screens in the frontend using that stored session
- The logged-in user must be used for createdBy / updatedBy / performedBy audit data

## Functional scope

### 1. Dashboard
Create a dashboard in Spanish with summary cards and recent activity:
- Total de productos
- Total de proveedores
- Total de lotes
- Stock total disponible
- Últimas entradas
- Últimas salidas
- Productos activos
- Productos deshabilitados
- Productos descontinuados

### 2. Suppliers
Create a Supplier catalog.
Only registered suppliers are allowed to be used when creating products.

Define practical fields, such as:
- Id
- Name
- Code or short key
- ContactName
- Phone
- Email
- Status
- Audit fields

Keep it minimal and practical for an MVP.

### 3. Product statuses
Create a product status catalog or enum to support:
- Active
- Disabled
- Discontinued

Rules:
- New products are created as Active by default
- Deleting a product is a soft delete by changing status to Disabled
- Support Discontinued as a valid status

### 4. Unit of measure
Create a UnitOfMeasure catalog.
Keep it simple and useful.

Possible examples:
- Unit
- Box
- Bottle
- Pack

Define minimal fields.

### 5. Products
Create a Product module with:
- Id
- Code
- Name
- SupplierId
- UnitOfMeasureId
- ProductStatusId
- Audit fields

Important rule for product code:
- Product code format must be: [supplierId]-[productId]
- The system must generate the code automatically after the product is created
- The code is used as a searchable identifier in the inventory entry flow

Behavior:
- A product can only be created if the supplier exists and is allowed/active
- Product code should be unique
- Product listing should support filters by code, name, supplier, and status

### 6. Users
Create a Users module with:
- Id
- Dni
- Username
- FirstName
- LastName
- Password
- Status (Active, Inactive)
- Audit fields

Requirements:
- Simple CRUD
- Login validation only checks username and password
- No password hashing required for this MVP unless added in a very simple way
- Seed at least one demo user
- Only active users can log in

### 7. Inventory lots
Create an InventoryLot module.

Fields:
- Id
- StockId or LotNumber
- ProductId
- QuantityAvailable
- ProductionDate
- ExpirationDate
- SupplierId
- Audit fields

Rules:
- Inventory is handled by lot
- QuantityAvailable can never be negative
- ExpirationDate cannot be earlier than ProductionDate
- Each lot belongs to one product
- Each lot should remain traceable through entries and exits

### 8. Stock entries
Create a StockEntry module for incoming product registration.

Fields:
- Id
- ProductId
- InventoryLotId
- QuantityReceived
- UnitOfMeasureId
- EnteredByUserId
- SupplierId
- SupplierContactPerson
- EntryDate
- ProductionDate
- ExpirationDate
- Audit fields

Required UX flow:
- In the entry screen, the user must be able to search a product by product code
- Product code format is [supplierId]-[productId]
- Once the product is found, the user can register a new entry
- Registering an entry creates a stock lot
- The entry increases available inventory
- The supplier should match the product supplier or follow a clear validation rule
- The logged-in user must be recorded automatically as the user who performed the entry

### 9. Stock exits / sales
Create a StockExit module for outgoing stock movement representing a basic sale.

Fields:
- Id
- ProductId
- InventoryLotId
- QuantityOut
- UnitOfMeasureId
- CustomerName
- PaymentTypeId
- AmountReceived
- ExitDate
- ProcessedByUserId
- Audit fields

Rules:
- A stock exit reduces quantity from a selected lot
- Do not allow exits if stock is insufficient
- The logged-in user must be recorded automatically
- AmountReceived is required
- The UI must show available lots for the selected product
- The user must choose from which lot the stock is reduced

### 10. Payment types
Create a simple PaymentType catalog or enum.
Examples:
- Cash
- Card
- Transfer

Keep it minimal.

## Audit fields
Include audit fields in the entities where it makes sense:
- CreatedAt
- CreatedByUserId
- UpdatedAt
- UpdatedByUserId

Optionally include:
- DeletedAt
- DeletedByUserId

But for Product deletion, the real functional delete behavior must be changing the status to Disabled.

## Business validations
Implement practical MVP validations:
- Required fields
- Product code unique
- Username unique
- Quantity must be greater than zero
- QuantityAvailable cannot go below zero
- ExpirationDate must be greater than or equal to ProductionDate
- Only active users can log in
- Only valid suppliers can be used
- Product must exist before creating entry or exit
- Exit quantity cannot exceed available stock in the selected lot

## Search and filters
Add useful list filters:
- Products: code, name, supplier, status
- Suppliers: name, status
- Users: username, status
- Inventory lots: product, code, lot, expiration
- Entries: date range, product, supplier
- Exits: date range, product, payment type

## Suggested UI pages in Spanish
Create a clean and presentable interface with these pages:
- Iniciar sesión
- Dashboard
- Productos
- Proveedores
- Unidades de medida
- Usuarios
- Inventario
- Entradas
- Salidas
- Tipos de pago

UI requirements:
- Spanish text
- Sidebar or top navigation
- Tables with actions
- Search/filter areas
- Modals or dedicated forms for create/edit
- Badges for statuses
- Confirmations for destructive actions
- Friendly empty states
- Clean design using Tailwind + shadcn/ui
- Responsive enough for demo purposes

## Seed/demo data
Seed enough demo data to make the app presentable:
- Supplier statuses if needed
- Product statuses
- Unit measures
- Payment types
- 2 or 3 suppliers
- 5 or more products
- 1 or 2 users
- A few stock entries
- A few stock exits

## API requirements
Create a backend API with endpoints for:
- auth
- users
- suppliers
- units of measure
- product statuses
- products
- inventory lots
- stock entries
- stock exits
- payment types
- dashboard summary

Keep API names and payloads clean and predictable.

## Frontend requirements
Create a frontend that:
- consumes the backend API
- stores session in localStorage
- restores session from localStorage on reload
- clears session on logout
- sends logged-in user context where needed
- has protected routes
- has a simple API client layer
- uses reusable components where practical
- keeps code easy to understand and modify

## Docker requirements
The application must run with docker compose.
Use:
- one container for backend
- one container for frontend
- persistent volume for SQLite database storage if practical

Avoid unnecessary services.
Do not add Redis, RabbitMQ, external auth, or anything unexpected.

## Deliverables
Generate:
1. final folder structure
2. backend project
3. frontend project
4. domain models
5. database schema
6. EF Core configuration and migrations
7. seed data
8. API endpoints
9. frontend pages and components
10. localStorage session handling
11. Dockerfiles
12. docker-compose.yml
13. README.md with local and Docker instructions

## Non-goals
Do NOT implement:
- advanced security
- JWT refresh token system
- roles and permissions
- invoicing/tax engine
- barcode scanner
- complex reporting
- ecommerce storefront
- online checkout
- payment gateway integration
- advanced warehouse logic

## Important coding style
Write beginner-friendly but clean code.
Use explicit naming.
Prefer readability over cleverness.
Keep the MVP demo-ready.
Do not introduce unexpected dependencies or architecture complexity.

## Final goal
Produce a working, presentable MVP that supports:
- login with localStorage session
- supplier management
- product management
- product auto-code generation as [supplierId]-[productId]
- inventory by lot
- stock entry flow
- stock exit / sale flow
- users
- audit fields
- dashboard
- Dockerized run with SQLite

Start by generating:
1. the proposed project structure,
2. the database/domain design,
3. the main backend and frontend modules,
and then continue implementing in a logical order.