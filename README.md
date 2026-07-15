# Products RESTful API

A production-ready RESTful CRUD API built with **.NET 8**, **ASP.NET Core**, **SQL Server / EF Core**, **JWT authentication with refresh token rotation**, **Serilog**, **FluentValidation**, **AutoMapper**, **API versioning**, **Swagger/OpenAPI**, and full **Docker** support.

---

## Architecture

Clean Architecture (Onion) with four layers:

```
Solution/
├── src/
│   ├── API/                  # ASP.NET Core Web API — controllers, middleware, filters
│   ├── Application/          # Business logic — DTOs, services, validators, interfaces
│   ├── Domain/               # Domain entities, exceptions, events (zero dependencies)
│   └── Infrastructure/       # EF Core, Identity, JWT, Serilog, repositories
├── tests/
│   ├── API.Tests/            # Controller unit tests (Moq + FluentAssertions)
│   ├── Application.Tests/    # Service unit tests (Moq + FluentAssertions)
│   └── Infrastructure.Tests/ # Repository tests (EF Core InMemory)
├── Dockerfile
└── docker-compose.yml
```

---

## Tech Stack

| Concern | Technology |
|---|---|
| Framework | .NET 8, ASP.NET Core Web API |
| ORM / Database | Entity Framework Core 8 + SQL Server |
| Authentication | JWT Bearer + Refresh Token rotation |
| Validation | FluentValidation 11 |
| Mapping | AutoMapper 12 |
| Logging | Serilog (console + rolling file) |
| Documentation | Swagger / OpenAPI (Swashbuckle) |
| API Versioning | Asp.Versioning.Mvc 8 |
| Testing | xUnit + Moq + FluentAssertions |
| Containerisation | Docker + Docker Compose |

---

## Database Schema

```sql
CREATE TABLE [dbo].[Product] (
    [Id]          INT            NOT NULL PRIMARY KEY IDENTITY(1,1),
    [ProductName] NVARCHAR(255)  NOT NULL,
    [CreatedBy]   NVARCHAR(100)  NOT NULL,
    [CreatedOn]   DATETIME       NOT NULL,
    [ModifiedBy]  NVARCHAR(100)  NULL,
    [ModifiedOn]  DATETIME       NULL
)

CREATE TABLE [dbo].[Item] (
    [Id]        INT  NOT NULL PRIMARY KEY IDENTITY(1,1),
    [ProductId] INT  NOT NULL FOREIGN KEY REFERENCES Product(Id),
    [Quantity]  INT  NOT NULL
)
```

---

## API Endpoints (v1)

### Authentication — `/api/v1/auth`

| Method | Path | Auth | Description |
|--------|------|------|-------------|
| POST | `/register` | None | Register a new user |
| POST | `/login` | None | Login — returns access + refresh tokens |
| POST | `/refresh-token` | None | Refresh access token |
| POST | `/revoke` | Bearer | Revoke refresh tokens |

### Products — `/api/v1/products`

| Method | Path | Roles | Description |
|--------|------|-------|-------------|
| GET | `/` | Any | Paginated list (`?pageNumber=1&pageSize=10`) |
| GET | `/{id}` | Any | Get product with items |
| POST | `/` | Admin, User | Create product |
| PUT | `/{id}` | Admin, User | Update product |
| DELETE | `/{id}` | Admin only | Delete product |

### Items — `/api/v1/items`

| Method | Path | Roles | Description |
|--------|------|-------|-------------|
| GET | `/` | Any | Paginated list |
| GET | `/{id}` | Any | Get single item |
| GET | `/by-product/{productId}` | Any | Items for a product |
| POST | `/` | Admin, User | Create item |
| PUT | `/{id}` | Admin, User | Update item quantity |
| DELETE | `/{id}` | Admin only | Delete item |

---

## Authentication Flow

```
1. POST /api/v1/auth/register  →  201 + { accessToken, refreshToken }
2. Use accessToken in header:  Authorization: Bearer <token>
3. When token expires:
   POST /api/v1/auth/refresh-token  { accessToken, refreshToken }  →  new token pair
4. On logout:  POST /api/v1/auth/revoke  (revokes all refresh tokens)
```

**Default seeded Admin:**
- Email: `admin@productsapi.com`
- Password: `Admin@123456`

---

## Running Locally (with SQL Server LocalDB)

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server / LocalDB

### Steps

```bash
# 1. Clone the repository
git clone <your-repo-url>
cd ProductsAPI

# 2. Apply database migrations (auto-applied on startup too)
dotnet ef database update \
  --project src/Infrastructure/ProductsAPI.Infrastructure.csproj \
  --startup-project src/API/ProductsAPI.API.csproj

# 3. Run the API
dotnet run --project src/API/ProductsAPI.API.csproj

# 4. Open Swagger UI
# http://localhost:5000/swagger
```

The `appsettings.Development.json` uses LocalDB by default:
```
Server=(localdb)\mssqllocaldb;Database=ProductsDB;Trusted_Connection=True;
```

---

## Running with Docker

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

```bash
# 1. Copy the example env file and fill in your values
cp .env.example .env
# Edit .env — set SA_PASSWORD, DB_CONNECTION, and JWT_SECRET

# 2. Start API + SQL Server
docker-compose up --build

# API available at: http://localhost:5000
# Swagger UI:       http://localhost:5000/swagger
```

Docker Compose reads credentials from the `.env` file (git-ignored). See `.env.example` for required variables. SQL Server starts first (health-checked), then the API. Migrations run automatically on startup.

---

## Running Tests

```bash
dotnet test

# With detailed output
dotnet test --verbosity normal

# Test results summary
dotnet test --logger "console;verbosity=detailed"
```

**34 tests** across 3 test projects (all passing).

---

## Security Measures

- JWT Bearer tokens (short-lived, 60 min) + Refresh token rotation
- Role-based authorization (`Admin` / `User`)
- Password policy enforced via ASP.NET Core Identity
- Account lockout after 5 failed attempts
- FluentValidation on all request DTOs
- CORS policy configurable via `appsettings.json`
- HTTPS redirection
- Security headers: `X-Content-Type-Options`, `X-Frame-Options`, `X-XSS-Protection`, `Referrer-Policy`
- `AsNoTracking()` on all read operations

---

## Performance

- `AsNoTracking()` for read-only EF Core queries
- Pagination on all collection endpoints (max 100 per page)
- Response compression middleware
- `async/await` throughout
- Indexed columns: `ProductName`, `ProductId` (on Item), `Token` and `UserId` (on RefreshToken)

---

## Deployment

### Environment Variables (override in docker-compose or Kubernetes)

| Variable | Description |
|---|---|
| `ConnectionStrings__DefaultConnection` | SQL Server connection string |
| `Jwt__Secret` | JWT signing key (min 32 chars) |
| `Jwt__Issuer` | Token issuer |
| `Jwt__Audience` | Token audience |
| `Jwt__AccessTokenExpiryMinutes` | Access token lifetime |
| `Jwt__RefreshTokenExpiryDays` | Refresh token lifetime |
