# E-Commerce API

An e-commerce back end built with **ASP.NET Core (.NET 8)**. It covers user accounts with JWT, a product catalog with search, filtering, sorting and pagination, a Redis-backed shopping basket, order creation, and card payments through **Stripe Payment Intents**.

## Features

- **Authentication:** registration and login with ASP.NET Core Identity and JWT bearer tokens (1 hour), email availability check, and a saved shipping address per user. Roles `Admin` and `SuperAdmin` are seeded.
- **Products:** catalog with brands and types, search by name, filter by brand and type, sorting (`NameAsc`, `NameDesc`, `PriceAsc`, `PriceDesc`), and pagination (default 5, max 10 per page).
- **Basket:** stored in Redis per basket id for 30 days, with quantity validation (1 to 50 per item).
- **Orders:** create an order from a basket with a delivery method, list your orders, get one order. Item prices and delivery cost are always read from the database, never from the client.
- **Payments:** the server creates or updates a Stripe PaymentIntent for the basket. The amount is calculated on the server from database prices plus the delivery cost, and the client secret is returned with the basket for the front end to confirm the payment.
- **Caching:** a custom `[Cashe]` action filter caches the brands and types endpoints in Redis.
- **Error handling:** global exception middleware that maps domain exceptions to `404`, `401` and `400` JSON responses, and a consistent validation error response.

## Checkout flow

1. The client saves the basket (items and chosen delivery method) with `POST /api/Baskets`.
2. The client calls `POST /api/Payments/{basketId}` with a JWT. The server recalculates the total from the database, creates or updates the Stripe PaymentIntent, and stores the `PaymentIntentId` and `clientSecret` in the basket.
3. The front end confirms the payment with Stripe using the client secret.
4. The client calls `POST /api/Orders` to create the order linked to that PaymentIntent.

## Tech stack

| Area | Technology |
| --- | --- |
| Framework | ASP.NET Core Web API, .NET 8 |
| Database | SQL Server, Entity Framework Core 8 (code first, migrations) |
| Auth | ASP.NET Core Identity, JWT Bearer |
| Basket and cache | Redis (StackExchange.Redis) |
| Payments | Stripe (Stripe.net, card payments in USD) |
| Mapping | AutoMapper |
| Docs | Swagger / OpenAPI (Swashbuckle) |

## Architecture

```
RouteDemo/                          Host: Program.cs, middleware, configuration
Core/Domain/                        Entities, exceptions, repository and specification contracts
Core/Service/                       Business logic: products, basket, orders, payments, auth, specifications, mapping
Core/ServiceAbastraction/           Service interfaces
Infrastructure/Persistence/         EF Core contexts, migrations, seed data, repositories, unit of work
Infrastructure/Presentation/        API controllers and the cache filter
Shared/                             DTOs, pagination and sorting models
```

Patterns used: Repository, Unit of Work, Specification (with a query evaluator), dependency injection, DTOs with AutoMapper. There are two databases: one for the catalog and orders, and one for Identity users.

## Getting started

**Prerequisites:** .NET 8 SDK on Windows, SQL Server, Redis on `localhost`, the EF Core CLI (`dotnet tool install --global dotnet-ef`), and a Stripe account in test mode.

```bash
git clone https://github.com/Mo7sensaber/E-Commerce-With-PaymentMethod.git
cd E-Commerce-With-PaymentMethod
```

Keep secrets out of the repo with user-secrets:

```bash
dotnet user-secrets init --project RouteDemo
dotnet user-secrets set "ConnectionStrings:CS" "Server=.;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True" --project RouteDemo
dotnet user-secrets set "ConnectionStrings:IdenConnection" "Server=.;Database=ECommerceDB.Identity;Trusted_Connection=True;TrustServerCertificate=True" --project RouteDemo
dotnet user-secrets set "ConnectionStrings:Redis" "localhost" --project RouteDemo
dotnet user-secrets set "JWToptions:SecretKey" "<your-long-random-secret>" --project RouteDemo
dotnet user-secrets set "StripeSettings:SecretKey" "<your-stripe-test-secret-key>" --project RouteDemo
```

The catalog database is migrated and seeded automatically at startup. Create the Identity database from its migrations first:

```bash
dotnet ef database update --project Infrastructure/Persistence --startup-project RouteDemo --context IdentityContext
```

Run the API:

```bash
dotnet run --project RouteDemo --launch-profile https
```

Swagger UI opens at `https://localhost:7161/swagger`. Register or log in, click **Authorize**, and enter `Bearer <token>`.

## API overview

| Module | Endpoints |
| --- | --- |
| Authentication | `POST /api/Authentication/Register`, `POST /api/Authentication/Login`, `GET /api/Authentication/emailexists?email=`, `GET /api/Authentication` (current user), `GET /api/Authentication/Address`, `PUT /api/Authentication/Address` |
| Products | `GET /api/Products` (query: `search`, `brandId`, `typeId`, `sort`, `pageNumber`, `pageSize`), `GET /api/Products/{id}`, `GET /api/Products/brands`, `GET /api/Products/types` |
| Basket | `GET /api/Baskets?id=`, `POST /api/Baskets`, `DELETE /api/Baskets?id=` |
| Orders (JWT) | `POST /api/Orders`, `GET /api/Orders`, `GET /api/Orders/{id}`, `GET /api/Orders/deliveryMethods` (public) |
| Payments (JWT) | `POST /api/Payments/{basketId}` |

`GET /api/Products/{id}` currently requires the `SuperAdmin` role. Request and response shapes are documented in Swagger.

## Current status and next steps

- **Payment confirmation:** there is no Stripe webhook yet, so order status is not updated from payment events. Adding a signature-verified webhook is the next step.
- **Basket access:** basket endpoints are not authenticated yet, and baskets are identified by a client-generated id.
- **Catalog management:** brands, types and products are read-only and come from seed data.

## Author

**Mohsen Saber**, Back-End Developer (ASP.NET Core)

- LinkedIn: https://www.linkedin.com/in/mohsen-saber-4b04bb259
- GitHub: https://github.com/Mo7sensaber
