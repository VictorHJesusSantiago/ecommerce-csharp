using MediatR;
using Ecommerce.Application.DTOs.Report;
using Ecommerce.Application.Wrappers;

namespace Ecommerce.Application.Handlers;

public class GetDashboardSummaryHandler : IRequestHandler<GetDashboardSummaryQuery, ApiResponse<DashboardSummaryDto>>
{
    public Task<ApiResponse<DashboardSummaryDto>> Handle(GetDashboardSummaryQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<DashboardSummaryDto>.FailResponse("Dashboard reporting is not configured.", 501));
    }
}

public class GetSalesReportHandler : IRequestHandler<GetSalesReportQuery, ApiResponse<SalesReportDto>>
{
    public Task<ApiResponse<SalesReportDto>> Handle(GetSalesReportQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<SalesReportDto>.FailResponse("Sales reporting is not configured.", 501));
    }
}

public class GetCustomerReportHandler : IRequestHandler<GetCustomerReportQuery, ApiResponse<CustomerReportDto>>
{
    public Task<ApiResponse<CustomerReportDto>> Handle(GetCustomerReportQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<CustomerReportDto>.FailResponse("Customer reporting is not configured.", 501));
    }
}

public class GetDashboardSummaryQuery : IRequest<ApiResponse<DashboardSummaryDto>> { }

public class GetSalesReportQuery : IRequest<ApiResponse<SalesReportDto>>
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? GroupBy { get; set; }
}

public class GetCustomerReportQuery : IRequest<ApiResponse<CustomerReportDto>>
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class ExportReportCommand : IRequest<ApiResponse<string>>
{
    public ExportRequest Request { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
}

public class GetSalesTrendQuery : IRequest<ApiResponse<List<DailySalesDto>>>
{
    public int Days { get; set; } = 30;
    public string? CategoryId { get; set; }
}
