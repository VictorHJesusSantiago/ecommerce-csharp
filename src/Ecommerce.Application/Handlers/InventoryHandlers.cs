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
using InventoryReportDto = Ecommerce.Application.DTOs.Inventory.InventoryReportDto;

namespace Ecommerce.Application.Handlers;

public class GetWarehousesHandler : IRequestHandler<GetWarehousesQuery, ApiResponse<List<WarehouseDto>>>
{
    public Task<ApiResponse<List<WarehouseDto>>> Handle(GetWarehousesQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<List<WarehouseDto>>.FailResponse("Warehouse lookup is not configured.", 501));
    }
}

public class GetWarehouseByIdHandler : IRequestHandler<GetWarehouseByIdQuery, ApiResponse<WarehouseDto>>
{
    public Task<ApiResponse<WarehouseDto>> Handle(GetWarehouseByIdQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<WarehouseDto>.FailResponse("Warehouse lookup is not configured.", 501));
    }
}

public class AdjustStockHandler : IRequestHandler<AdjustStockCommand, ApiResponse<InventoryMovementDto>>
{
    public Task<ApiResponse<InventoryMovementDto>> Handle(AdjustStockCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<InventoryMovementDto>.FailResponse("Stock adjustments are not configured.", 501));
    }
}

public class TransferStockHandler : IRequestHandler<TransferStockCommand, ApiResponse<InventoryMovementDto>>
{
    public Task<ApiResponse<InventoryMovementDto>> Handle(TransferStockCommand request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<InventoryMovementDto>.FailResponse("Stock transfers are not configured.", 501));
    }
}

public class GetInventoryReportHandler : IRequestHandler<GetInventoryReportQuery, ApiResponse<InventoryReportDto>>
{
    public Task<ApiResponse<InventoryReportDto>> Handle(GetInventoryReportQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<InventoryReportDto>.FailResponse("Inventory reporting is not configured.", 501));
    }
}

public class GetSuppliersHandler : IRequestHandler<GetSuppliersQuery, ApiResponse<List<SupplierDto>>>
{
    public Task<ApiResponse<List<SupplierDto>>> Handle(GetSuppliersQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<List<SupplierDto>>.FailResponse("Supplier lookup is not configured.", 501));
    }
}

public class GetWarehousesQuery : IRequest<ApiResponse<List<WarehouseDto>>>
{
    public bool? IsActive { get; set; }
}

public class GetWarehouseByIdQuery : IRequest<ApiResponse<WarehouseDto>>
{
    public Guid Id { get; set; }
}

public class AdjustStockCommand : IRequest<ApiResponse<InventoryMovementDto>>
{
    public AdjustStockRequest Request { get; set; } = null!;
    public string? PerformedBy { get; set; }
}

public class TransferStockCommand : IRequest<ApiResponse<InventoryMovementDto>>
{
    public TransferStockRequest Request { get; set; } = null!;
    public string? PerformedBy { get; set; }
}

public class GetInventoryReportQuery : IRequest<ApiResponse<InventoryReportDto>>
{
    public Guid? WarehouseId { get; set; }
}

public class GetSuppliersQuery : IRequest<ApiResponse<List<SupplierDto>>>
{
    public bool? IsActive { get; set; }
}
