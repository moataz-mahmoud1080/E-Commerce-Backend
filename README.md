# E-Commerce Backend API

A backend RESTful API for an E-Commerce platform built using ASP.NET Core Web API and Clean Architecture principles.

## Technologies & Tools

- ASP.NET Core Web API
- C# / .NET 9
- Entity Framework Core
- SQL Server
- Redis
- ASP.NET Core Identity
- JWT Authentication & Authorization
- Stripe Payment Integration
- AutoMapper
- Swagger / OpenAPI

## Architecture

The solution is organized into four main layers:

- **E_Commerce.API:** Handles HTTP requests, controllers, middleware, and API configuration.
- **E_Commerce.Application:** Contains business services, DTOs, interfaces, specifications, and application logic.
- **E_Commerce.Domain:** Contains core business entities and contracts.
- **E_Commerce.Infrastructure:** Handles database access, repositories, Identity, Redis, and external payment integration.

## Main Features

- User Registration and Login.
- JWT-based Authentication and Authorization.
- Product Catalog Management.
- Product Filtering, Searching, Sorting, and Pagination.
- Shopping Basket Management.
- Order Creation and Management.
- Stripe Payment Integration.
- Payment Webhook Handling.
- Redis-based Caching.
- Entity Framework Core Migrations.
- Repository and Unit of Work Patterns.
- Specification Pattern.
- Result Pattern.

## Database

The application uses SQL Server with Entity Framework Core.

It includes separate database contexts for:

- Store Data.
- Identity Data.

## Getting Started

1. Clone the repository.
2. Open `E_Commerce.sln` using Visual Studio.
3. Configure the required application settings using `appsettings.example.json`.
4. Configure your SQL Server connection strings.
5. Configure Redis.
6. Add your own Stripe API credentials.
7. Apply the Entity Framework Core migrations.
8. Run the API project.

## API Documentation

Swagger / OpenAPI is used to explore and test the available API endpoints.

## Security

Never commit real API keys, JWT secrets, database credentials, or other sensitive configuration values.

## Project Status

Backend development completed. Frontend integration is the next development phase.
