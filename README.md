# AriaShop

An online electronics store built with Nuxt 4 on the frontend and ASP.NET Core 8 on the backend.
It covers the full purchase flow — browsing, cart, checkout, order history — plus a complete admin panel.

| Light | Dark |
| --- | --- |
| ![Light theme](docs/screenshots/home-light.jpg) | ![Dark theme](docs/screenshots/home-dark.jpg) |

## Features

**Storefront**

- Home page, product listing with search and filters (category, price range, stock, sorting), product detail page
- Cart for guests (browser storage) and signed-in users (database), merged automatically after login
- Checkout, order confirmation and order history
- Light and dark theme, remembered per visitor

**Admin panel**

- Dashboard with revenue, order counts, weekly sales chart and best-selling products
- Create, edit and delete products with image upload
- Manage categories
- Update order statuses (cancelling an order returns its items to stock)

## Tech stack

### Frontend

**Nuxt 4** — Vue framework with server-side rendering. The home page, product listing and product detail are rendered on the server for a faster first paint and crawlable product content. File-based routing, layouts and middleware come from Nuxt itself.

**Vue 3 (Composition API)** — every component is written with `<script setup>` and TypeScript.

**Pinia** — holds the cart state. Guest carts live in `localStorage`, signed-in carts live in the database, and the two are merged after login.

**Tailwind CSS 4** — utility-first styling on top of semantic color tokens (`surface`, `content`, `line`, `muted`, `dim`) defined as CSS variables. Light and dark mode work by swapping those variables, so components are not written twice.

**TypeScript** — shared types for every API response in `frontend/app/types`, so contract changes surface at compile time.

### Backend

**ASP.NET Core 8 Web API** — REST controllers split into `Models`, `Dtos`, `Services` and `Controllers`. Request validation uses data annotations.

**Entity Framework Core 8** — code-first data access with versioned migrations (`Migrations/`). Relationships, unique indexes and decimal precision are configured in `AppDbContext`.

**SQL Server** — the primary database.

**JWT + BCrypt** — session-less authentication. The token carries the user id and role and is stored in a cookie, so server-side rendering works and middleware can guard protected routes. Passwords are hashed with BCrypt, and there are two roles: `Admin` and `Customer`.

**Swagger** — API documentation and testing at `/swagger`, with bearer token support.

### Implementation notes

- Prices and stock are re-validated on the server when an order is placed, so tampering with the cart in the browser has no effect.
- Cancelling an order restocks its items.
- Uploaded images are stored in `wwwroot/uploads` and served as static files.
- Seed data (categories, products and a few orders) is created on first run.

## Project structure

```
frontend/
  app/
    assets/css/      design tokens and component styles
    components/      shared components and admin UI
    composables/     useAuth, useApi, useTheme, useFormat, useToast
    layouts/         default and admin
    middleware/      auth and admin guards
    pages/           storefront pages and /admin
    stores/          cart
    types/           API types

backend/
  Controllers/       Auth, Products, Categories, Cart, Orders, Admin
  Data/              DbContext and seeding
  Dtos/              request and response contracts
  Middleware/        global error handling
  Migrations/        EF Core migrations
  Models/            entities
  Services/          TokenService, SlugHelper, DtoMapper
  wwwroot/uploads/   product images
```

## Getting started

Requirements: .NET SDK 8, Node.js 20+, SQL Server

**Backend**

```bash
cd backend
dotnet restore
dotnet ef database update
dotnet run
```

The API listens on `http://localhost:5080` and Swagger is at `/swagger`.
The connection string lives in `backend/appsettings.json`.

**Frontend**

```bash
cd frontend
npm install
cp .env.example .env
npm run dev
```

The site runs on `http://localhost:3000`.

## Admin account

```
email:    admin@ariashop.ir
password: Admin@123
```

Sign in, then open “Admin panel” from the user menu.

## API

| Method | Route | Description |
| --- | --- | --- |
| POST | `/api/auth/register` | Sign up |
| POST | `/api/auth/login` | Sign in |
| GET | `/api/auth/me` | Current user |
| GET | `/api/products` | Product list (paging, search, filters) |
| GET | `/api/products/featured` | Featured products |
| GET | `/api/products/{id-or-slug}` | Product detail |
| GET | `/api/categories` | Categories |
| GET/POST/PUT/DELETE | `/api/cart` | Cart |
| POST | `/api/cart/merge` | Merge a guest cart |
| POST | `/api/orders` | Place an order |
| GET | `/api/orders` | My orders |
| GET/POST/PUT/DELETE | `/api/admin/products` | Product management |
| GET/POST/PUT/DELETE | `/api/admin/categories` | Category management |
| GET/PUT | `/api/admin/orders` | Order management |
| GET | `/api/admin/stats` | Dashboard statistics |
| POST | `/api/admin/upload` | Image upload |

---

Developed by [m.g.hashemlou@gmail.com](mailto:m.g.hashemlou@gmail.com)
