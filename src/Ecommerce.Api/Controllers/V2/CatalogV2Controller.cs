using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Api.Controllers;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("2.0")]
[ApiController]
[AllowAnonymous]
public class CatalogV2Controller : ControllerBase
{
    [HttpGet("products")]
    public IActionResult GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "The V2 catalog is not configured.");
    }
}
