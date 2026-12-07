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

public class SearchHandler : IRequestHandler<SearchQuery, ApiResponse<SearchResultDto>>
{
    public Task<ApiResponse<SearchResultDto>> Handle(SearchQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<SearchResultDto>.FailResponse("Search is not configured.", 501));
    }
}

public class GetAutocompleteHandler : IRequestHandler<GetAutocompleteQuery, ApiResponse<SearchAutocompleteDto>>
{
    public Task<ApiResponse<SearchAutocompleteDto>> Handle(GetAutocompleteQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<SearchAutocompleteDto>.FailResponse("Search suggestions are not configured.", 501));
    }
}

public class GetTrendingSearchesHandler : IRequestHandler<GetTrendingSearchesQuery, ApiResponse<List<TrendingSearchDto>>>
{
    public Task<ApiResponse<List<TrendingSearchDto>>> Handle(GetTrendingSearchesQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<List<TrendingSearchDto>>.FailResponse("Trending searches are not configured.", 501));
    }
}

public class GetSearchAnalyticsHandler : IRequestHandler<GetSearchAnalyticsQuery, ApiResponse<SearchAnalyticsDto>>
{
    public Task<ApiResponse<SearchAnalyticsDto>> Handle(GetSearchAnalyticsQuery request, CancellationToken ct)
    {
        return Task.FromResult(ApiResponse<SearchAnalyticsDto>.FailResponse("Search analytics are not configured.", 501));
    }
}

public class SearchQuery : IRequest<ApiResponse<SearchResultDto>>
{
    public string Query { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; } = true;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class GetAutocompleteQuery : IRequest<ApiResponse<SearchAutocompleteDto>>
{
    public string Query { get; set; } = string.Empty;
    public int MaxSuggestions { get; set; } = 10;
}

public class GetTrendingSearchesQuery : IRequest<ApiResponse<List<TrendingSearchDto>>>
{
    public int Count { get; set; } = 10;
}

public class GetSearchAnalyticsQuery : IRequest<ApiResponse<SearchAnalyticsDto>>
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
