using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Ecommerce.Infrastructure.Repositories;
using System.Security.Claims;

namespace Ecommerce.Api.SignalR;

[Authorize]
public class OrderNotificationHub : Hub
{
    private readonly ILogger<OrderNotificationHub> _logger;
    private readonly IOrderRepository _orders;

    public OrderNotificationHub(ILogger<OrderNotificationHub> logger, IOrderRepository orders)
    {
        _logger = logger;
        _orders = orders;
    }

    public override async Task OnConnectedAsync()
    {
        _logger.LogInformation("Client connected to OrderNotificationHub: {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public async Task JoinOrderGroup(string orderId)
    {
        if (!Guid.TryParse(orderId, out var parsedOrderId))
            throw new HubException("Invalid order id.");

        var order = await _orders.GetByIdAsync(parsedOrderId, Context.ConnectionAborted);
        if (order is null || (!IsPrivileged() && !IsCurrentUser(order.UserId)))
            throw new HubException("Order not found or access denied.");

        var normalizedOrderId = parsedOrderId.ToString("D");
        await Groups.AddToGroupAsync(Context.ConnectionId, $"order_{normalizedOrderId}");
        _logger.LogInformation("Client {ConnectionId} joined authorized order group {OrderId}", Context.ConnectionId, normalizedOrderId);
    }

    public async Task LeaveOrderGroup(string orderId)
    {
        if (Guid.TryParse(orderId, out var parsedOrderId))
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"order_{parsedOrderId:D}");
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task SendOrderUpdate(string orderId, string status)
    {
        if (!Guid.TryParse(orderId, out var parsedOrderId) ||
            await _orders.GetByIdAsync(parsedOrderId, Context.ConnectionAborted) is null)
            throw new HubException("Order not found.");

        var normalizedOrderId = parsedOrderId.ToString("D");
        await Clients.Group($"order_{normalizedOrderId}").SendAsync("OrderStatusUpdated", normalizedOrderId, status);
    }

    public async Task SendNotification(string message)
    {
        await Clients.Caller.SendAsync("ReceiveNotification", message);
    }
}

[Authorize(Roles = "Admin,Manager")]
public class AdminNotificationHub : Hub
{
    private readonly ILogger<AdminNotificationHub> _logger;

    public AdminNotificationHub(ILogger<AdminNotificationHub> logger) => _logger = logger;

    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "admins");
        await base.OnConnectedAsync();
    }

}

[Authorize]
public class NotificationHub : Hub
{
    private readonly ILogger<NotificationHub> _logger;

    public NotificationHub(ILogger<NotificationHub> logger) => _logger = logger;

    public async Task SendPersonalNotification(Guid userId, string title, string message, string? actionUrl = null)
    {
        if (!IsCurrentUser(userId))
            throw new HubException("Access denied.");

        await Clients.Group($"user_{userId}").SendAsync("PersonalNotification", title, message, actionUrl);
    }

    public async Task JoinUserGroup(Guid userId)
    {
        if (!IsCurrentUser(userId))
            throw new HubException("Access denied.");

        await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
    }

    private bool IsCurrentUser(Guid userId) =>
        Guid.TryParse(Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var currentUserId) && currentUserId == userId;
}

internal static class HubAuthorizationExtensions
{
    public static bool IsCurrentUser(this Hub hub, Guid userId) =>
        Guid.TryParse(hub.Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var currentUserId) && currentUserId == userId;

    public static bool IsPrivileged(this Hub hub) =>
        hub.Context.User?.IsInRole("Admin") == true || hub.Context.User?.IsInRole("Manager") == true;
}
