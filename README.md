# E-commerce Backend

A modern, scalable e-commerce backend service built with ASP.NET Core and SignalR for real-time notifications, order updates, and customer support chat.

## Features

- **Real-time Communication**: SignalR hubs for instant notifications and chat
- **REST API**: Comprehensive REST endpoints for notification and chat management
- **Entity Framework Core**: Robust data access with SQL Server support
- **Logging**: Structured logging with Serilog
- **Swagger/OpenAPI**: Interactive API documentation
- **CORS Enabled**: Pre-configured for frontend integration
- **Database Migrations**: Automatic migrations on startup

## Tech Stack

- **.NET 8.0**: Latest .NET framework
- **ASP.NET Core**: Web framework
- **SignalR**: Real-time communication protocol
- **Entity Framework Core**: ORM
- **SQL Server**: Database (LocalDB for development)
- **Serilog**: Structured logging
- **Swagger**: API documentation

## Prerequisites

- .NET 8.0 SDK or later
- SQL Server LocalDB or SQL Server
- Visual Studio Code or Visual Studio

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/yourusername/E-commerce.git
cd E-commerce
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Create and Apply Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Build

```bash
dotnet build
```

### 5. Run

```bash
dotnet run
```

The application will start on `http://localhost:5000`.

## API Endpoints

### Health Check
- `GET /api/health` - Service health status

### Notifications
- `GET /api/notifications/{userId}` - Get user notifications
- `POST /api/notifications` - Create notification
- `PUT /api/notifications/{id}/read` - Mark as read
- `DELETE /api/notifications/{id}` - Delete notification

### Chat
- `GET /api/chat/room/{room}` - Get room messages
- `POST /api/chat` - Post message

## SignalR Hubs

### Notification Hub (`/hubs/notifications`)
- `SendNotification(userId, title, message)` - Send notification to user
- `SubscribeToUser(userId)` - Subscribe to user notifications

### Chat Hub (`/hubs/chat`)
- `JoinRoom(room)` - Join a chat room
- `SendMessage(room, sender, content)` - Send message to room
- `LeaveRoom(room)` - Leave a chat room

## Development

### Running in Development Mode

```bash
dotnet watch run
```

### Accessing Swagger API Docs

Navigate to `https://localhost:5001/swagger` when the application is running.

### Database Migrations

Create a new migration:
```bash
dotnet ef migrations add MigrationName
```

Update database:
```bash
dotnet ef database update
```

## Logging

Logs are configured using Serilog and are written to:
- Console output
- File: `logs/realtime-*.txt` (rolling daily)

## CORS Configuration

By default, CORS is enabled for:
- `http://localhost:3000` (React/Next.js typical port)
- `http://localhost:5173` (Vite typical port)

Modify the CORS policy in `Program.cs` for production environments.

## Project Structure

```
RealtimeBackend/
├── Controllers/           # API endpoints
├── Data/                 # Database context
├── Hubs/                 # SignalR hubs
├── Models/               # Domain models
├── Repositories/         # Data repositories
├── Services/             # Business logic
├── Properties/           # Project properties and launch settings
├── appsettings.json      # Configuration
└── Program.cs            # Application entry point
```

## Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/YourFeature`
3. Commit your changes: `git commit -m 'Add YourFeature'`
4. Push to the branch: `git push origin feature/YourFeature`
5. Submit a pull request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Support

For issues and questions, please open an issue on the GitHub repository.

## Roadmap

- [ ] Authentication & Authorization
- [ ] User presence tracking
- [ ] Message persistence improvements
- [ ] Unit and integration tests
- [ ] Docker support
- [ ] Kubernetes deployment
- [ ] Performance monitoring
