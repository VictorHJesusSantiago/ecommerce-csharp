using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Manager")]
public class ReportsController : ControllerBase
{
    [HttpGet("revenue")]
    public IActionResult GetRevenueReport([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Revenue reporting is not configured.");
    }

    [HttpGet("sales")]
    public IActionResult GetSalesReport([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Sales reporting is not configured.");
    }

    [HttpGet("products")]
    public IActionResult GetProductReport([FromQuery] int top = 10)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Product reporting is not configured.");
    }

    [HttpGet("customers")]
    public IActionResult GetCustomerReport([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Customer reporting is not configured.");
    }

    [HttpGet("inventory")]
    public IActionResult GetInventoryReport()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Inventory reporting is not configured.");
    }

    [HttpGet("marketing")]
    public IActionResult GetMarketingReport([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Marketing reporting is not configured.");
    }

    [HttpGet("payments")]
    public IActionResult GetPaymentReport([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Payment reporting is not configured.");
    }
}
