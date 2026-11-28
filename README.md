# QuickBite – Fast Food Ordering API

ASP.NET Core Web API for a small fast-food ordering system. The solution targets .NET 10 and uses PostgreSQL, EF Core Code First, JWT, BCrypt and Scalar.

## Database and secrets

The project is configured for the existing PostgreSQL database `FoodOrder` on `localhost:5432`, with login `salehabbasov`. DBeaver is a database client; the API connects directly to the PostgreSQL server. Connection information and JWT signing secret are stored locally with .NET User Secrets, not in source control or `appsettings.json`.

To configure the secrets on another machine:

```sh
cd Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=FoodOrder;Username=salehabbasov;Password=YOUR_POSTGRES_PASSWORD"
dotnet user-secrets set "Jwt:Secret" "PUT_A_RANDOM_SECRET_OF_AT_LEAST_32_CHARACTERS_HERE"
```

Use the PostgreSQL login password for `YOUR_POSTGRES_PASSWORD`. Make the JWT secret long and random, and keep it separate from the database password. The local development machine already has the connection settings saved in User Secrets.

## Admin setup

Public registration always assigns the `Customer` role. It never accepts a role from the request. To securely seed one administrator, configure these local secrets before starting the API:

```sh
dotnet user-secrets set "AdminSeed:Email" "admin@example.com"
dotnet user-secrets set "AdminSeed:FullName" "QuickBite Admin"
dotnet user-secrets set "AdminSeed:Password" "CHOOSE_A_STRONG_PASSWORD"
```

On startup, if all three values are present, the application creates the configured admin only when that email is not already registered. The password is stored as a BCrypt hash. Do not use the example email/password as credentials.

## Apply migrations and run

```sh
dotnet tool install --global dotnet-ef --version 10.0.14
dotnet ef database update --project Api/Api.csproj --startup-project Api/Api.csproj
dotnet run --project Api/Api.csproj
```

The initial schema and the entity constraints migration are in `Api/Persistence/Migrations`. The current `FoodOrder` database has both migrations applied.

- Scalar: `/scalar/v1`
- OpenAPI document: `/openapi/v1.json`
- Scalar has a Bearer JWT authorization scheme. Register/login, copy the token, then authorize protected requests.

## Main endpoints

| Method | Route | Access |
|---|---|---|
| POST | `/api/auth/register` | Public, creates Customer |
| POST | `/api/auth/login` | Public |
| GET | `/api/categories` | Public active categories; Admin sees all |
| POST, PUT `/{id}`, DELETE `/{id}` | `/api/categories` | Admin |
| GET | `/api/products?categoryId={id}` | Public active products; Admin sees all |
| GET | `/api/products/{id}` | Public active details; Admin can inspect inactive |
| POST, PUT `/{id}`, DELETE `/{id}` | `/api/products` | Admin |
| PUT | `/api/products/{id}/ingredients` | Admin, replaces customization options |
| GET, POST, PUT `/{id}`, DELETE `/{id}` | `/api/ingredients` | Admin |
| POST, GET | `/api/orders` | Authenticated; customer sees only own orders |
| GET | `/api/orders/{id}` | Customer owner or Admin |
| POST | `/api/orders/{id}/cancel` | Customer; only own Pending order |
| PUT | `/api/orders/{id}/status` | Admin; only next valid status |
| GET | `/api/reports/sales?from=...&to=...` | Admin |
| GET | `/api/reports/best-selling-products?from=...&to=...` | Admin |

Order request example (IDs must refer to active menu rows):

```json
{
  "orderType": "Delivery",
  "deliveryAddress": "Baku, Nizami street 1",
  "items": [
    {
      "productId": "00000000-0000-0000-0000-000000000000",
      "quantity": 2,
      "removedIngredients": [],
      "addedIngredients": []
    }
  ]
}
```

The server validates ingredient options, computes all prices/discounts/fees, and saves an order snapshot inside a transaction. Admin order listing accepts optional `from`, `to`, `status`, and `type` query filters. Report dates use the order `CreatedAt` timestamp; send ISO-8601 timestamps for the intended interval.

## Project layout

- `Api/Application/Controllers` – HTTP endpoints and response codes
- `Api/Application/DTOs` – record request/response types and validation
- `Api/Application/Services` – authentication, menu, order and report rules
- `Api/Domain` – entities, enums and per-entity EF configurations
- `Api/Persistence` – EF Core context, generic repository and migrations
- `Api/Infrastructure/Authentication` – OpenAPI Bearer security setup

Run `dotnet build QuickBite.slnx` after making changes. `appsettings.json` contains only non-sensitive defaults; never commit secrets.
