using MediatR;
using Ecommerce.Application.DTOs.Product;
using Ecommerce.Application.DTOs.Order;
using Ecommerce.Application.DTOs.User;
using Ecommerce.Application.DTOs.Cart;
using Ecommerce.Application.DTOs.Review;
using Ecommerce.Application.DTOs.Marketing;
using Ecommerce.Application.DTOs.Catalog;
using Ecommerce.Application.DTOs.Inventory;
using Ecommerce.Application.DTOs.Notification;
using Ecommerce.Application.DTOs.CMS;
using Ecommerce.Application.DTOs.Report;
using Ecommerce.Application.DTOs.Search;
using Ecommerce.Application.Wrappers;

namespace Ecommerce.Application.Handlers;

public class GetNotificationByIdHandler : IRequestHandler<GetNotificationByIdQuery, ApiResponse<NotificationDto>>
{
    public Task<ApiResponse<NotificationDto>> Handle(GetNotificationByIdQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<NotificationDto>.FailResponse("Notification lookup is not configured.", 501));
    }
}

public class GetUserNotificationsHandler : IRequestHandler<GetUserNotificationsQuery, ApiResponse<List<NotificationDto>>>
{
    public Task<ApiResponse<List<NotificationDto>>> Handle(GetUserNotificationsQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<List<NotificationDto>>.FailResponse("Notification retrieval is not configured.", 501));
    }
}

public class MarkNotificationAsReadHandler : IRequestHandler<MarkNotificationAsReadCommand, ApiResponse>
{
    public Task<ApiResponse> Handle(MarkNotificationAsReadCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse.FailResponse("Notification updates are not configured.", 501));
    }
}

public class MarkAllNotificationsAsReadHandler : IRequestHandler<MarkAllNotificationsAsReadCommand, ApiResponse>
{
    public Task<ApiResponse> Handle(MarkAllNotificationsAsReadCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse.FailResponse("Notification updates are not configured.", 501));
    }
}

public class SendNotificationHandler : IRequestHandler<SendNotificationCommand, ApiResponse<NotificationDto>>
{
    public Task<ApiResponse<NotificationDto>> Handle(SendNotificationCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<NotificationDto>.FailResponse("Notification delivery is not configured.", 501));
    }
}

public class GetNotificationByIdQuery : IRequest<ApiResponse<NotificationDto>>
{
    public Guid Id { get; set; }
}

public class GetUserNotificationsQuery : IRequest<ApiResponse<List<NotificationDto>>>
{
    public Guid UserId { get; set; }
    public int Limit { get; set; } = 50;
    public bool UnreadOnly { get; set; }
}

public class MarkNotificationAsReadCommand : IRequest<ApiResponse>
{
    public Guid NotificationId { get; set; }
    public Guid UserId { get; set; }
}

public class MarkAllNotificationsAsReadCommand : IRequest<ApiResponse>
{
    public Guid UserId { get; set; }
}

public class SendNotificationCommand : IRequest<ApiResponse<NotificationDto>>
{
    public SendNotificationRequest Request { get; set; } = null!;
    public string? SentBy { get; set; }
}
