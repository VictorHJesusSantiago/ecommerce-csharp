using Ecommerce.Application.DTOs.CMS;
using Ecommerce.Application.DTOs.Marketing;
using Ecommerce.Application.DTOs.Report;
using Ecommerce.Application.Wrappers;

namespace Ecommerce.Application.Interfaces;

public interface IBannerService
{
    Task<ApiResponse<List<BannerDto>>> GetActiveBannersAsync(string position, CancellationToken cancellationToken = default);
    Task<ApiResponse<BannerDto>> CreateBannerAsync(CreateBannerRequest request, CancellationToken cancellationToken = default);
}

public interface IDashboardService
{
    Task<ApiResponse<DashboardDto>> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<ApiResponse<SalesSummaryDto>> GetSalesSummaryAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
}

public interface IReportService
{
    Task<ApiResponse<SalesSummaryDto>> GetSalesReportAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<ApiResponse<CustomerAnalyticsDto>> GetCustomerAnalyticsAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);
    Task<ApiResponse<InventoryReportDto>> GetInventoryReportAsync(CancellationToken cancellationToken = default);
}

public interface ICmsService
{
    Task<ApiResponse<CmsPageDto>> GetPageBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<ApiResponse<CmsPageDto>> CreatePageAsync(CreateCmsPageRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<CmsPageDto>> UpdatePageAsync(Guid id, UpdateCmsPageRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse> PublishPageAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface INavigationService
{
    Task<ApiResponse<List<NavigationMenuDto>>> GetMenusByLocationAsync(string location, CancellationToken cancellationToken = default);
    Task<ApiResponse<NavigationMenuDto>> CreateMenuAsync(CreateNavigationMenuRequest request, CancellationToken cancellationToken = default);
}
