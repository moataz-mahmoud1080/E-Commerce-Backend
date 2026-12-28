# E-Commerce Backend API (.NET 8)

A REST API for an e-commerce store, built with ASP.NET Core Web API on a four-layer Clean Architecture solution. It covers the full buying flow: user registration and login with JWT, a product catalog with filtering, sorting and pagination, a Redis-backed shopping basket, orders with delivery methods, and Stripe card payments confirmed through a signature-verified webhook.

Built between October and December 2026 as a self-study project (the EF Core migrations span 30 Oct to 9 Dec 2026).

## Architecture

The solution has four projects with dependencies pointing inward: `API -> Infrastructure -> Application -> Domain`.

```
E_Commerce.API             Presentation
E_Commerce.Application     Business logic
E_Commerce.Domain          Entities and contracts
E_Commerce.Infrastructure  Data access and external services
```

| Project | Responsibility |
| --- | --- |
| `E_Commerce.Domain` | Entities (`Product`, `ProductBrand`, `ProductType`, `CustomerBasket`, `BasketItem`, `Order`, `OrderItem`, `OrderAddress`, `DeliveryMethod`), the `OrderStatus` enum, a generic `BaseEntity<T>`, and the contracts the outer layers implement: `IGenericRepository`, `IUnitOfWork`, `ISpecification`, `IBasketRepository`, `ICachRepository`, `IDataSeeder`. No dependencies on other projects. |
| `E_Commerce.Application` | Business services (`ProductService`, `BasketService`, `OrderService`, `PaymentsService`, `AuthenticationService`, `CachService`) behind interfaces, DTOs, AutoMapper profiles, the specification classes used for querying, and a small `Result` / `Error` type so services return success or a typed failure instead of throwing. |
| `E_Commerce.Infrastructure` | EF Core: `StorDbContext` (catalog, orders, delivery methods) and `StoreIdentityDbContext` (users, roles, addresses) with their configurations, migrations and seeders. Also the repository and unit-of-work implementations, the specification evaluator, Redis repositories, ASP.NET Core Identity, JWT token generation and the Stripe payment gateway. |
| `E_Commerce.API` | Controllers, the `RedisCachAttribute` response-cache filter, the `ApiBaseController` that maps `Result` failures to problem-details responses (400/401/403/404/409/500), the static file mapping for product images, and the composition root in `Program.cs`. |

The project also uses the specification pattern for queries, the repository and unit-of-work patterns over EF Core, a `Result` return type instead of exceptions for expected failures, and dependency injection throughout.

## Tech stack

| Area | Package / technology | Version |
| --- | --- | --- |
| Runtime | .NET (target framework `net8.0`) | 8 |
| Web | ASP.NET Core Web API | 8 |
| ORM | Microsoft.EntityFrameworkCore.SqlServer | 8.0.31 |
| Migrations | Microsoft.EntityFrameworkCore.Tools | 8.0.31 |
| Identity | Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.33 |
| Auth | Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.33 |
| Cache | StackExchange.Redis | 3.4.5 |
| Payments | Stripe.net | 53.2.1 |
| Mapping | AutoMapper | 15.1.3 |
| API docs | Swashbuckle.AspNetCore | 6.6.2 |
| Database | SQL Server (two databases: store and identity) | - |
| Cache server | Redis | - |

## Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB, Developer or Express edition, or a Docker container)
- Redis (local install or `docker run -p 6379:6379 redis`)
- The EF Core CLI, if you want to run migrations by hand:

  ```
  dotnet tool install --global dotnet-ef
  ```

## Getting started

1. Clone the repository:

   ```
   git clone https://github.com/moataz-mahmoud1080/E-Commerce-Backend.git
   cd E-Commerce-Backend
   ```

2. Create your local settings file. `appsettings.json` is git-ignored, so start from the example:

   ```
   cp E_Commerce.API/appsettings.example.json E_Commerce.API/appsettings.json
   ```

3. Fill in the values. The keys below are the ones the code actually reads (note the spellings, they are the property names in the code):

   ```json
   {
     "ConnectionStrings": {
       "DefualtConnection": "Server=localhost;Database=ECommerceStore;Trusted_Connection=True;TrustServerCertificate=True",
       "IdentityConnection": "Server=localhost;Database=ECommerceIdentity;Trusted_Connection=True;TrustServerCertificate=True",
       "RedisConnection": "localhost:6379"
     },
     "UrlSettings": { "BaseUrl": "https://localhost:7080" },
     "JWT": {
       "SecretKey": "<at least 20 characters>",
       "Issuer": "https://localhost:7080",
       "Audience": "https://localhost:7080",
       "ExpirationInMinutes": 60
     },
     "Stripe": {
       "SecretKey": "sk_test_...",
       "DefulteCurrency": "usd",
       "WebhookSecret": "whsec_..."
     }
   }
   ```

   `UrlSettings:BaseUrl` is the API's own address; it is prefixed to product image paths when products are returned.

4. Apply the migrations. The solution has two contexts (four store migrations and one identity migration), so the command runs twice:

   ```
   dotnet ef database update --project E_Commerce.Infrastructure --startup-project E_Commerce.API --context StorDbContext
   dotnet ef database update --project E_Commerce.Infrastructure --startup-project E_Commerce.API --context StoreIdentityDbContext
   ```

   This step is optional: on startup the two seeders call `MigrateAsync` and apply any pending migrations themselves.

5. Run the API:

   ```
   dotnet run --project E_Commerce.API
   ```

   The `http` profile listens on `http://localhost:5045` and the `https` profile on `https://localhost:7080`.

6. Open Swagger: `https://localhost:7080/swagger` (or `http://localhost:5045/swagger`).

7. To test the payment webhook locally, forward Stripe events to the API and put the printed signing secret in `Stripe:WebhookSecret`:

   ```
   stripe listen --forward-to https://localhost:7080/api/payments/webhook
   ```

### Two notes before you run it

- The catalog seeder reads `products.json`, `brands.json`, `types.json` and `delivery.json` from a `DataSeed` folder next to the built assembly. That folder is not in the repository, so the catalog tables start empty and the seeder logs a missing-file error. Add the files (or your own rows) to see products.
- Swagger does not currently define the JWT security scheme, so protected endpoints have no Authorize button; send the token with `Authorization: Bearer <token>` by hand. The committed `swagger.json` documents all 19 operations.

## API endpoints

19 endpoints across five controllers. `JWT` means the route is marked `[Authorize]` and needs a bearer token.

### Authentication (`/api/Authentication`)

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| POST | `/api/Authentication/register` | Public | Register with email, password, user name and display name; returns the user plus a JWT |
| POST | `/api/Authentication/login` | Public | Log in with email and password; returns the user plus a JWT |
| GET | `/api/Authentication/emailexists?email=` | Public | Check whether an email is already registered |
| GET | `/api/Authentication/cuurentuser` | JWT | Current user with a freshly issued token |
| GET | `/api/Authentication/address` | JWT | The current user's saved shipping address |
| PUT | `/api/Authentication` | JWT | Insert or update the current user's shipping address |

### Products (`/api/Products`)

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| GET | `/api/Products` | JWT | Paged product list. Query parameters: `BrandId`, `TypeId`, `SearchValue`, `Sort` (`None`, `NameAsc`, `NameDesc`, `PriceAsc`, `PriceDesc`), `PageIndex`, `PageSize` (default 5, max 10). Response is cached in Redis for 100 seconds |
| GET | `/api/Products/{id}` | Public | One product by integer id |
| GET | `/api/Products/brands` | Public | All brands |
| GET | `/api/Products/types` | Public | All product types |

### Baskets (`/api/Baskets`)

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| GET | `/api/Baskets/{id}` | Public | Basket by id, read from Redis |
| POST | `/api/Baskets` | Public | Create or update a basket |
| DELETE | `/api/Baskets/{id}` | Public | Delete a basket |

The basket id is generated by the client; the basket itself lives in Redis as JSON, with a 30-day TTL by default.

### Orders (`/api/Orders`)

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| POST | `/api/Orders` | JWT | Create an order from a basket (`BasketId`, `DeliveryMethodId`, `ShipToAddress`). Prices are re-read from the database, not taken from the basket; the basket is deleted after the order is saved |
| GET | `/api/Orders` | JWT | All orders belonging to the current user |
| GET | `/api/Orders/{id}` | JWT | One of the current user's orders by GUID |
| GET | `/api/Orders/deliverymethods` | Public | Available delivery methods and their cost |

### Payments (`/api/Payments`)

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| POST | `/api/Payments/{basketId}` | JWT | Create or update the Stripe PaymentIntent for a basket and return the basket with its `clientSecret` |
| POST | `/api/Payments/webhook` | Stripe signature | Stripe webhook for `payment_intent.succeeded` and `payment_intent.payment_failed` |

## How authentication works

Users are stored with ASP.NET Core Identity (`IdentityCore` with roles, over `StoreIdentityDbContext`). `register` and `login` check the credentials through `UserManager`, load the user's roles, and `TokenService` signs a JWT with HMAC-SHA256 using `JWT:SecretKey`. The token carries the user id, email and user name claims plus one role claim per role, and expires after `JWT:ExpirationInMinutes` (60 by default).

On the way in, the JWT bearer handler validates issuer, audience, lifetime and signing key, with `ClockSkew` set to zero. Protected actions read the caller's email from the token (`ApiBaseController.GetEmailFromToken`) and use it to scope baskets and orders, so a user only ever sees their own orders. Expected failures come back as RFC 7807 problem details with a status code mapped from the error type.

## How the Stripe webhook is verified

`POST /api/Payments/webhook` reads the raw request body and calls `EventUtility.ConstructEvent(body, Request.Headers["Stripe-Signature"], Stripe:WebhookSecret)`. Stripe's library recomputes the HMAC of the payload with the webhook secret and compares it with the signature header, so a request that was not signed by Stripe (or was tampered with) throws a `StripeException` and the endpoint answers 400 without touching any order.

On a valid event, `payment_intent.succeeded` sets the matching order to `PaymentReceived` and `payment_intent.payment_failed` sets it to `PaymentFailed`; orders are matched by their stored PaymentIntent id. The payment amount is built from the basket's product prices plus the delivery method cost before the PaymentIntent is created.

## What I would do next

- **Tests.** Unit tests for the services and specifications, and integration tests for the endpoints with `WebApplicationFactory` against a throwaway SQL Server and Redis container.
- **Docker.** A `Dockerfile` for the API and a `docker-compose.yml` with SQL Server and Redis, so the project runs with one command.
- **Deployment and CI.** A GitHub Actions workflow that builds and tests on every push, then deploys to a hosting target with configuration supplied as environment variables or secrets instead of `appsettings.json`.
- **Logging and observability.** Structured logging (Serilog) with request logging, health checks for SQL Server and Redis, and correlation ids on the webhook path.
- **Small cleanups.** Ship the seed data files so the catalog starts populated, define the JWT security scheme in Swagger, and make authorization consistent across controllers (today `GET /api/Products` requires a token while the other catalog routes are anonymous).

## Repository layout

```
E_Commerce.API/             Controllers, filters, Program.cs, static product images, swagger.json
E_Commerce.Application/     Services, DTOs, specifications, AutoMapper profiles, Result type
E_Commerce.Domain/          Entities, enums, repository and unit-of-work contracts
E_Commerce.Infrastructure/  DbContexts, migrations, repositories, Identity, JWT, Redis, Stripe
```

## Configuration and secrets

`appsettings.json` and `appsettings.*.json` are git-ignored; only `appsettings.example.json` is committed, with the keys and blank values. No connection strings, JWT secrets or Stripe keys are in the repository.
