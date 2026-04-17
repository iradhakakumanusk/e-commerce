# E-commerce Backend Project Instructions

## Overview
This is an ASP.NET Core 8.0 e-commerce backend service featuring:
- SignalR hubs for real-time order notifications and customer support chat
- REST API for order, notification, and inventory management
- Entity Framework Core with SQL Server
- Structured logging with Serilog

## Project Structure
- `Controllers/` - REST API endpoints
- `Hubs/` - SignalR hubs for real-time communication
- `Data/` - Entity Framework database context
- `Models/` - Domain models
- `Services/` - Business logic services
- `Repositories/` - Data access patterns

## Key Workflows

### Development
1. Restore dependencies: `dotnet restore`
2. Build: `dotnet build`
3. Run with watch: `dotnet watch run`
4. Access Swagger: https://localhost:5001/swagger

### Database
1. Create migration: `dotnet ef migrations add MigrationName`
2. Update database: `dotnet ef database update`

### GitHub Publishing
See [GITHUB_PUBLISH.md](../GITHUB_PUBLISH.md) for complete steps

## Development Notes
- SignalR hubs: `/hubs/notifications` and `/hubs/chat`
- REST API base: `/api`
- CORS enabled for localhost:3000 and localhost:5173
- Logs saved to `logs/` directory

## When Working with Code
- Use nullable reference types (enabled in project)
- Follow async/await patterns
- Add logging for important operations
- Use dependency injection for services
