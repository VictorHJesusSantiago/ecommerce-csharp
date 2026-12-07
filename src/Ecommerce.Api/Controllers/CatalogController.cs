using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class CatalogController : ControllerBase
{
    [HttpGet("products")]
    public IActionResult GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Catalog listing is not configured.");
    }

    [HttpGet("products/{id:guid}")]
    public IActionResult GetProduct(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Catalog lookup is not configured.");
    }

    [HttpGet("categories")]
    public IActionResult GetCategories()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Category listing is not configured.");
    }

    [HttpGet("categories/{id:guid}")]
    public IActionResult GetCategory(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Category lookup is not configured.");
    }

    [HttpGet("brands")]
    public IActionResult GetBrands()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Brand listing is not configured.");
    }

    [HttpGet("brands/{id:guid}")]
    public IActionResult GetBrand(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Brand lookup is not configured.");
    }
}
