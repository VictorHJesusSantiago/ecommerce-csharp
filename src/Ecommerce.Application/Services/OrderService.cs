using Ecommerce.Application.DTOs.Order;
using Microsoft.Extensions.Logging;
using Ecommerce.Application.Wrappers;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities.Ordering;
using System.Linq.Expressions;
using DomainOrderStatus = Ecommerce.Domain.Entities.Ordering.OrderStatus;

namespace Ecommerce.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IOrderRepository orderRepo, ILogger<OrderService> logger)
    {
        _orderRepo = orderRepo;
        _logger = logger;
    }

    public Task<ApiResponse<OrderDto>> PlaceOrderAsync(Guid userId, PlaceOrderRequest request, CancellationToken ct = default) =>
        Task.FromResult(ApiResponse<OrderDto>.FailResponse("Checkout pricing and payment providers are not configured.", 501));

    public async Task<ApiResponse<OrderDto>> GetOrderByIdAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _orderRepo.GetByIdAsync(id, ct);
        if (order is null)
            return ApiResponse<OrderDto>.FailResponse("Order not found.", 404);
        return ApiResponse<OrderDto>.SuccessResponse(MapToDto(order));
    }

    public async Task<ApiResponse<OrderDto>> GetOrderByNumberAsync(string orderNumber, CancellationToken ct = default)
    {
        var order = await _orderRepo.GetByOrderNumberAsync(orderNumber, ct);
        if (order is null)
            return ApiResponse<OrderDto>.FailResponse("Order not found.", 404);
        return ApiResponse<OrderDto>.SuccessResponse(MapToDto(order));
    }

    public async Task<ApiResponse<List<OrderDto>>> GetCustomerOrdersAsync(Guid userId, int page, int pageSize, CancellationToken ct = default)
    {
        if (page < 1 || pageSize is < 1 or > 100)
            return ApiResponse<List<OrderDto>>.FailResponse("Page must be positive and page size must be between 1 and 100.", 400);

        var (orders, _) = await _orderRepo.GetPagedAsync(
            order => order.UserId == userId,
            query => query.OrderByDescending(order => order.CreatedAt), page, pageSize, ct);
        var paged = orders.Select(MapToDto).ToList();
        return ApiResponse<List<OrderDto>>.SuccessResponse(paged);
    }

    public async Task<ApiResponse<PagedResponse<OrderDto>>> GetOrdersAsync(OrderSearchRequest request, CancellationToken ct = default)
    {
        if (request.Page < 1 || request.PageSize is < 1 or > 100)
            return ApiResponse<PagedResponse<OrderDto>>.FailResponse("Page must be positive and page size must be between 1 and 100.", 400);

        Expression<Func<Order, bool>> predicate = o =>
            (!request.UserId.HasValue || o.UserId == request.UserId) &&
            (!request.Status.HasValue || o.Status == (DomainOrderStatus)request.Status.Value) &&
            (!request.FromDate.HasValue || o.CreatedAt >= request.FromDate) &&
            (!request.ToDate.HasValue || o.CreatedAt <= request.ToDate);

        var (orders, totalCount) = await _orderRepo.GetPagedAsync(
            predicate, query => query.OrderByDescending(order => order.CreatedAt),
            request.Page, request.PageSize, ct);
        var paged = orders.Select(MapToDto).ToList();

        var response = PagedResponse<OrderDto>.Create(paged, totalCount, request.Page, request.PageSize);
        return ApiResponse<PagedResponse<OrderDto>>.SuccessResponse(response);
    }

    public async Task<ApiResponse<OrderDto>> UpdateOrderStatusAsync(Guid id, UpdateOrderStatusRequest request, string? updatedBy, CancellationToken ct = default)
    {
        var order = await _orderRepo.GetByIdAsync(id, ct);
        if (order is null)
            return ApiResponse<OrderDto>.FailResponse("Order not found.", 404);

        if (!Enum.IsDefined(request.Status))
            return ApiResponse<OrderDto>.FailResponse("Order status is invalid.", 400);

        var targetStatus = (DomainOrderStatus)(int)request.Status;
        if (!CanTransition(order.Status, targetStatus))
            return ApiResponse<OrderDto>.FailResponse("The requested order status transition is not allowed.", 409);

        order.Status = targetStatus;
        order.UpdatedAt = DateTime.UtcNow;

        order.StatusHistory.Add(new OrderHistory
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Status = request.Status.ToString(),
            Notes = request.Notes,
            CreatedBy = updatedBy,
            CreatedAt = DateTime.UtcNow
        });

        await _orderRepo.UpdateAsync(order, ct);
        _logger.LogInformation("Order {OrderNumber} status updated to {Status}", order.OrderNumber, request.Status);

        return ApiResponse<OrderDto>.SuccessResponse(MapToDto(order));
    }

    public async Task<ApiResponse> CancelOrderAsync(Guid id, string? reason, string? cancelledBy, CancellationToken ct = default)
    {
        var order = await _orderRepo.GetByIdAsync(id, ct);
        if (order is null)
            return ApiResponse.FailResponse("Order not found.", 404);

        if (!order.CanBeCancelled)
            return ApiResponse.FailResponse("Cannot cancel order in current status.", 400);

        order.Cancel(reason);
        order.Notes = reason;

        order.StatusHistory.Add(new OrderHistory
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Status = DomainOrderStatus.Cancelled.ToString(),
            Notes = reason,
            CreatedBy = cancelledBy,
            CreatedAt = DateTime.UtcNow
        });

        await _orderRepo.UpdateAsync(order, ct);
        _logger.LogInformation("Order {OrderNumber} cancelled", order.OrderNumber);

        return ApiResponse.SuccessResponse("Order cancelled successfully.");
    }

    public Task<ApiResponse<decimal>> CalculateTaxAsync(Guid userId, CancellationToken ct = default) =>
        Task.FromResult(ApiResponse<decimal>.FailResponse("Tax calculation is not configured.", 501));

    private static OrderDto MapToDto(Order o) => new()
    {
        Id = o.Id,
        OrderNumber = o.OrderNumber,
        Status = o.Status.ToString(),
        SubTotal = o.SubTotal,
        TaxAmount = o.TaxAmount,
        ShippingCost = o.ShippingCost,
        DiscountAmount = o.DiscountAmount,
        TotalAmount = o.TotalAmount,
        ItemCount = o.Items.Count,
        CreatedAt = o.CreatedAt,
        Items = o.Items.Select(i => new OrderItemDto
        {
            ProductName = i.ProductName,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            TotalPrice = i.TotalPrice
        }).ToList()
    };

    private static bool CanTransition(DomainOrderStatus current, DomainOrderStatus next) => current switch
    {
        DomainOrderStatus.Pending => next is DomainOrderStatus.Confirmed or DomainOrderStatus.Cancelled or DomainOrderStatus.Failed,
        DomainOrderStatus.Confirmed => next is DomainOrderStatus.Processing or DomainOrderStatus.Cancelled or DomainOrderStatus.Failed,
        DomainOrderStatus.Processing => next is DomainOrderStatus.Shipped or DomainOrderStatus.Cancelled or DomainOrderStatus.OnHold or DomainOrderStatus.Failed,
        DomainOrderStatus.Shipped => next is DomainOrderStatus.InTransit or DomainOrderStatus.Delivered or DomainOrderStatus.OnHold,
        DomainOrderStatus.InTransit => next is DomainOrderStatus.Delivered or DomainOrderStatus.OnHold,
        DomainOrderStatus.OnHold => next is DomainOrderStatus.Processing or DomainOrderStatus.Shipped or DomainOrderStatus.Cancelled,
        _ => false
    };
}
using Microsoft.Extensions.Logging;
