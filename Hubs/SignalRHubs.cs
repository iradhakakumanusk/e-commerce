using Microsoft.AspNetCore.SignalR;

namespace Ecommerce.Hubs;

public class NotificationHub : Hub
{
    private readonly ILogger<NotificationHub> _logger;

    public NotificationHub(ILogger<NotificationHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        _logger.LogInformation($"User connected: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation($"User disconnected: {Context.ConnectionId}");
        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendNotification(string userId, string title, string message)
    {
        _logger.LogInformation($"Sending notification to {userId}");
        await Clients.All.SendAsync("ReceiveNotification", new
        {
            userId,
            title,
            message,
            timestamp = DateTime.UtcNow
        });
    }

    public async Task SubscribeToUser(string userId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{userId}");
        _logger.LogInformation($"Connection {Context.ConnectionId} subscribed to user {userId}");
    }

    public async Task SendUserNotification(string userId, string title, string message)
    {
        await Clients.Group($"user-{userId}").SendAsync("ReceiveNotification", new
        {
            title,
            message,
            timestamp = DateTime.UtcNow
        });
    }
}

public class ChatHub : Hub
{
    private readonly ILogger<ChatHub> _logger;

    public ChatHub(ILogger<ChatHub> logger)
    {
        _logger = logger;
    }

    public async Task JoinRoom(string room)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, room);
        _logger.LogInformation($"User {Context.ConnectionId} joined room {room}");
        await Clients.Group(room).SendAsync("UserJoined", new
        {
            userId = Context.ConnectionId,
            timestamp = DateTime.UtcNow
        });
    }

    public async Task SendMessage(string room, string sender, string content)
    {
        _logger.LogInformation($"Message from {sender} in room {room}");
        await Clients.Group(room).SendAsync("ReceiveMessage", new
        {
            sender,
            content,
            room,
            timestamp = DateTime.UtcNow
        });
    }

    public async Task LeaveRoom(string room)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, room);
        _logger.LogInformation($"User {Context.ConnectionId} left room {room}");
        await Clients.Group(room).SendAsync("UserLeft", new
        {
            userId = Context.ConnectionId,
            timestamp = DateTime.UtcNow
        });
    }
}
