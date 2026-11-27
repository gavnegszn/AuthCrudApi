# AuthCrudApi

A production-ready ASP.NET Core 9 Web API implementing **ASP.NET Core Identity**, **JWT Bearer Authentication**, **Entity Framework Core (SQL Server)**, **Swagger/OpenAPI** with interactive Bearer authorization, and **Products CRUD** with pagination and search.

## Architecture Overview

- **`Controllers/`** — `AuthController` (`register`, `login`, `me`), `ProductsController` (`GET`, `GET/{id}`, `POST`, `PUT`, `DELETE`), and `HealthController` (`GET /health`).
- **`Services/`** — `AuthService`, `TokenService`, and `ProductService` implementing business logic behind `IAuthService`, `ITokenService`, and `IProductService`.
- **`DTOs/`** — Request and response contracts with DataAnnotations validation and pagination envelopes (`PagedResponse<T>`).
- **`Models/`** — `ApplicationUser` (extending `IdentityUser`), `Product`, and `JwtSettings`.
- **`Data/`** — `ApplicationDbContext` (`IdentityDbContext<ApplicationUser>`) and `DbInitializer` for idempotent production-safe migrations and initial product seeding.
- **`Middleware/`** — `GlobalExceptionMiddleware` (RFC 7807 `ProblemDetails`) and `RequestLoggingMiddleware`.
- **`Extensions/`** — Modular service and HTTP pipeline registration helpers.
- **`wwwroot/`** — Responsive light/dark landing page (`index.html`, `css/site.css`) with live `/health` telemetry and custom Swagger UI theme (`swagger-ui/custom.css`).

## Local Setup

1. Ensure the **.NET 9 SDK** and **SQL Server LocalDB** (or SQL Server) are installed.
2. Verify `appsettings.json` / `appsettings.Development.json` connection string (`DefaultConnection`) and `Jwt` settings (for production, always override via `appsettings.Production.json` or environment variables—never commit secrets).
3. Restore packages, apply EF Core migrations, and run:

```powershell
dotnet restore
dotnet ef database update
dotnet run
```

4. Open:
   - Landing page: `https://localhost:<port>/`
   - Swagger UI: `https://localhost:<port>/swagger`
   - Health check: `https://localhost:<port>/health`

## Endpoints Summary

| Method | Route | Access | Description |
| --- | --- | --- | --- |
| `GET` | `/health` | Public | API readiness & SQL Server connection check |
| `POST` | `/api/auth/register` | Public | Register new user and return JWT + expiry + user info |
| `POST` | `/api/auth/login` | Public | Authenticate user and return JWT + expiry + user info |
| `GET` | `/api/auth/me` | Bearer JWT | Get current authenticated user info |
| `GET` | `/api/products` | Bearer JWT | Paginated products list (`pageNumber`, `pageSize`, `search`, `category`) |
| `GET` | `/api/products/{id}` | Bearer JWT | Get a single product by ID |
| `POST` | `/api/products` | Bearer JWT | Create a new product (`201 Created`) |
| `PUT` | `/api/products/{id}` | Bearer JWT | Update an existing product |
| `DELETE` | `/api/products/{id}` | Bearer JWT | Delete a product (`204 No Content`) |
