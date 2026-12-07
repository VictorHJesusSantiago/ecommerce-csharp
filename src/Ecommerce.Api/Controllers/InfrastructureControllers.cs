using Microsoft.AspNetCore.Mvc;
using Ecommerce.Application.Wrappers;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(ILogger<DashboardController> logger) => _logger = logger;

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    public IActionResult GetDashboard()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Dashboard reporting is not configured.");
    }

    [HttpGet("sales")]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult GetSalesReport([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Sales reporting is not configured.");
    }
}
