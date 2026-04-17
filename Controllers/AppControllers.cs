using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ecommerce.Models;
using Ecommerce.Data;

namespace Ecommerce.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly ILogger<NotificationsController> _logger;
    private readonly ApplicationDbContext _dbContext;

    public NotificationsController(ILogger<NotificationsController> logger, ApplicationDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<List<Notification>>> GetUserNotifications(string userId)
    {
        var notifications = await _dbContext.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return Ok(notifications);
    }

    [HttpPost]
    public async Task<ActionResult<Notification>> CreateNotification([FromBody] NewNotificationRequest request)
    {
        var notification = new Notification
        {
            Title = request.Title,
            Message = request.Message,
            UserId = request.UserId,
            IsRead = false
        };

        await _dbContext.Notifications.AddAsync(notification);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation($"Notification created: {notification.Id}");
        return CreatedAtAction(nameof(GetUserNotifications), new { userId = notification.UserId }, notification);
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var notification = await _dbContext.Notifications.FindAsync(id);
        if (notification == null)
            return NotFound();

        notification.IsRead = true;
        notification.UpdatedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNotification(int id)
    {
        var notification = await _dbContext.Notifications.FindAsync(id);
        if (notification == null)
            return NotFound();

        _dbContext.Notifications.Remove(notification);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }
}

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly ILogger<ChatController> _logger;
    private readonly ApplicationDbContext _dbContext;

    public ChatController(ILogger<ChatController> logger, ApplicationDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    [HttpGet("room/{room}")]
    public async Task<ActionResult<List<ChatMessage>>> GetRoomMessages(string room, [FromQuery] int limit = 50)
    {
        var messages = await _dbContext.ChatMessages
            .Where(m => m.Room == room)
            .OrderByDescending(m => m.Timestamp)
            .Take(limit)
            .ToListAsync();

        return Ok(messages.OrderBy(m => m.Timestamp));
    }

    [HttpPost]
    public async Task<ActionResult<ChatMessage>> PostMessage([FromBody] NewChatMessageRequest request)
    {
        var message = new ChatMessage
        {
            Sender = request.Sender,
            Content = request.Content,
            Room = request.Room
        };

        await _dbContext.ChatMessages.AddAsync(message);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation($"Chat message saved: {message.Id}");
        return CreatedAtAction(nameof(GetRoomMessages), new { room = message.Room }, message);
    }
}

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public ActionResult<object> GetHealth()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow,
            version = "1.0.0"
        });
    }
}

public class NewNotificationRequest
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? UserId { get; set; }
}

public class NewChatMessageRequest
{
    public string Sender { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Room { get; set; } = string.Empty;
}
