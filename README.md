![.NET](https://img.shields.io/badge/.NET-8.0-blueviolet)
![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-brightgreen)
![Database](https://img.shields.io/badge/Database-SQL%20Server-blue)
![Caching](https://img.shields.io/badge/Caching-Redis-red)
![License](https://img.shields.io/badge/License-MIT-lightgrey)
# E.Commerce.Solution

E.Commerce.Solution is a modular, layered e‑commerce backend built with .NET, applying clean architecture principles and separation of concerns between API, presentation, services, persistence, domain, and shared libraries.

---

## Table of Contents

- [Overview](#overview)
- [Solution Structure](#solution-structure)
- [Core Features](#core-features)
- [Technology Stack](#technology-stack)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Configuration](#configuration)
  - [Database Migrations & Seeding](#database-migrations--seeding)
  - [Running the API](#running-the-api)
- [Projects](#projects)
  - [E.Commerce.WebApi](#ecommercewebapi)
  - [E.Commerce.Presentation](#ecommercepresentation)
  - [E.Commerce.Services & E.Commerce.Services.Abstraction](#ecommerceservices--ecommerceservicesabstraction)
  - [E.Commerce.Persistence](#ecommercepersistence)
  - [E.Commerce.Domain](#ecommercedomain)
  - [E.Commerce.Shared](#ecommerceshared)
- [Business Modules](#business-modules)
- [Caching & Performance](#caching--performance)
- [Error Handling](#error-handling)
- [Conventions & Guidelines](#conventions--guidelines)
- [Future Improvements](#future-improvements)

---

## Overview

This solution provides the backend for an e‑commerce system, including product catalog, basket, ordering, payments, and identity management.  
The codebase is organized into multiple projects to keep domain logic, infrastructure, and API endpoints cleanly separated and testable.

---

## Solution Structure

The solution contains the following main projects:

- `E.Commerce.WebApi` – Host project exposing HTTP endpoints.
- `E.Commerce.Presentation` – Controllers and API presentation layer.
- `E.Commerce.Services` – Application/business services implementation.
- `E.Commerce.Services.Abstraction` – Service interfaces (contracts).
- `E.Commerce.Persistence` – EF Core DbContexts, configurations, migrations, and data seeding.
- `E.Commerce.Domain` – Domain entities and core business rules.
- `E.Commerce.Shared` – Shared DTOs, common result types, and cross‑cutting helpers.

This structure follows a layered / clean architecture style:
`WebApi` → `Presentation` → `Services` → `Persistence` / `Domain` / `Shared`.

---

## Core Features

- **Product Catalog**
  - Products, brands, and types.
  - Filtering, sorting, and pagination using strongly‑typed query parameters and specifications.

- **Basket**
  - Customer baskets with basket items.
  - Adding/removing/updating items and quantities.

- **Orders**
  - Order creation from customer basket.
  - Order items, delivery method, and shipping address.
  - Order status tracking.

- **Payments**
  - Payment intent management (e.g. storing `PaymentIntentId` on orders).
  - Integration point for external payment providers (e.g. Stripe or similar).

- **Identity & Authentication**
  - User registration and login.
  - User addresses and profiles.
  - JWT or token‑based authentication (configurable in WebApi).

- **Caching**
  - Redis‑based caching for read‑heavy endpoints using a custom `RedisCacheAttribute`.

- **Error Handling & Result Wrapper**
  - Unified response format via shared `Result` / `Error` models.
  - Centralized exception handling and API response factory.

---

## Technology Stack

- **Platform**: .NET (recommendation: .NET 8 or latest LTS).
- **Web**: ASP.NET Core Web API.
- **Data Access**: Entity Framework Core.
- **Database**: SQL Server (or any EF‑compatible relational DB via connection string).
- **Authentication**: ASP.NET Core Identity.
- **Caching**: Redis.
- **Build & Dependency Management**: `dotnet` CLI and NuGet.

> ⚠️ Adjust versions and tools above to match your actual setup if different.

---

## Getting Started

### Prerequisites

- .NET SDK (8.0 or latest LTS).
- SQL Server instance (local or remote).
- Redis instance (local or remote) for caching.
- (Optional) Payment provider account/keys if payment integration is enabled (e.g. Stripe).

### Configuration

Configuration is mainly done via `appsettings.json` and environment variables in the `E.Commerce.WebApi` project:

- **Connection Strings**
  - `StoreDbContext` connection string (products/orders DB).
  - `StoreIdentityDbContext` connection string (identity DB).

- **Redis**
  - Redis connection string (e.g. `localhost:6379`).

- **JWT / Auth**
  - Token options (issuer, audience, secret key) if JWT is used.

- **Payment**
  - API keys and configuration for the payment provider (if implemented).

Example (simplified):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=StoreDb;Trusted_Connection=True;MultipleActiveResultSets=true",
    "IdentityConnection": "Server=.;Database=StoreIdentityDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  "Redis": {
    "ConnectionString": "localhost:6379"
  },
  "Jwt": {
    "Issuer": "your-issuer",
    "Audience": "your-audience",
    "Key": "super-secure-key"
  },
  "Payment": {
    "Provider": "Stripe",
    "SecretKey": "sk_xxx",
    "PublishableKey": "pk_xxx"
  }
}
