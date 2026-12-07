using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class SearchController : ControllerBase
{
    [HttpGet]
    public IActionResult Search([FromQuery] string q, [FromQuery] string category = null, [FromQuery] decimal? minPrice = null, [FromQuery] decimal? maxPrice = null, [FromQuery] string sort = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Product search is not configured.");
    }

    [HttpGet("autocomplete")]
    public IActionResult Autocomplete([FromQuery] string q)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Search suggestions are not configured.");
    }

    [HttpGet("suggestions")]
    public IActionResult GetSuggestions([FromQuery] string q)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Search suggestions are not configured.");
    }

    [HttpGet("popular")]
    public IActionResult GetPopularSearches()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Popular searches are not configured.");
    }

    [HttpGet("trending")]
    public IActionResult GetTrendingSearches()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Trending searches are not configured.");
    }

    [HttpGet("recent")]
    public IActionResult GetRecentSearches()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Recent searches are not configured.");
    }
}
