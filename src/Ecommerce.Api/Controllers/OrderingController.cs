using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrderingController : ControllerBase
{
    [HttpPost("orders")]
    public IActionResult CreateOrder([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Order creation is not configured.");
    }

    [HttpGet("orders/{id:guid}")]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult GetOrder(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Order lookup is not configured.");
    }

    [HttpPut("orders/{id:guid}/status")]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult UpdateOrderStatus(Guid id, [FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Order status updates are not configured.");
    }

    [HttpPost("orders/{id:guid}/cancel")]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult CancelOrder(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Order cancellation is not configured.");
    }
}
