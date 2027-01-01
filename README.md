# Maskan Landing & Shop API

An **ASP.NET Core (.NET 10)** backend for a landing page and **online shop**, built with Clean Architecture. It serves the shop (products, checkout, orders, payments, discounts) and the site content (jobs, magazine, FAQ, guides, forms, reviews, contact requests), with OTP authentication, SMS and MinIO file storage.

## Features

### Shop
- Products, categories and custom product fields.
- Checkout, orders, invoices, payments and payment methods.
- Discount codes and campaigns.
- Shop reports and bulk SMS.
- Admin shop endpoints protected by the `ShoppingManagementPolicy` authorization policy.

### Landing page and content
- Jobs, job sections and job requests.
- Magazine articles, guides, FAQ and FAQ types.
- Form builder, reviews, multimedia and social network links.
- Contact requests.

### Platform
- OTP authentication and JWT bearer tokens with role-based authorization.
- SMS and email services.
- File storage with MinIO.
- PostgreSQL with EF Core, migrations applied on startup.
- Structured logging with Serilog, health checks, Swagger, Scalar and ReDoc.
- Docker support.

## Architecture

```mermaid
graph TD
    Client[Landing page / shop frontend] --> Api[Landing.Api<br/>Carter endpoints, middleware]
    Api --> Application[Landing.Application<br/>feature services, validators]
    Application --> Domain[Landing.Domain<br/>entities, enums]
    Application --> Infrastructure[Landing.Infrastructure<br/>EF Core, identity, external services]
    Infrastructure --> PG[(PostgreSQL)]
    Infrastructure --> MinIO[(MinIO)]
    Infrastructure --> SMS[SMS / Email providers]
```

## Tech stack

| Area | Technology |
|------|------------|
| Runtime | .NET 10, ASP.NET Core |
| Endpoints | Carter |
| ORM | Entity Framework Core |
| Database | PostgreSQL |
| Storage | MinIO |
| Auth | JWT bearer, OTP |
| Logging | Serilog |
| API docs | Swagger, Scalar, ReDoc |
| Tests | xUnit |
| Containers | Docker |

## Getting started

```bash
git clone https://github.com/mmrzjavv/maskan-landing-shop-api.git
cd maskan-landing-shop-api
dotnet restore
```

Configure the PostgreSQL connection string and the MinIO, SMS, email and JWT settings in `Landing.Api/appsettings.json`, user secrets or environment variables. Do not commit real secrets.

```bash
dotnet run --project Landing.Api
```

- Swagger UI: `/swagger`
- Scalar: `/scalar/v1`
- ReDoc: `/docs`

### Docker

```bash
docker build -t maskan-landing-shop-api -f Landing.Api/Dockerfile .
docker run -p 8080:8080 maskan-landing-shop-api
```

## API areas

| Route prefix | Area |
|--------------|------|
| `/api/v1/auth` | OTP authentication |
| `/api/v1/shop` | Public shop endpoints |
| `/api/v1/admin` | Shop administration |
| `/api/v1/users` | User management |
| `/api/v1/jobs`, `/api/v1/job-sections`, `/api/v1/job-requests` | Jobs |
| `/api/v1/magazines`, `/api/v1/guide`, `/api/v1/faq`, `/api/v1/faq-types` | Content |
| `/api/v1/forms`, `/api/v1/review`, `/api/v1/multi-media`, `/api/v1/social-networks` | Forms, reviews, media |
| `/api/v1/contact-requests` | Contact requests |
| `/api/v1/report` | Reports |

## Testing

```bash
dotnet test
```

## Project structure

```text
AllInOne.sln
Landing.Api/             endpoints, middleware, configuration, Dockerfile
Landing.Application/     feature services (Shop, Jobs, FAQ, Forms, ...)
Landing.Domain/          entities and enums
Landing.Infrastructure/  EF Core, migrations, identity, external services
Landing.Test/            unit and integration tests
```
