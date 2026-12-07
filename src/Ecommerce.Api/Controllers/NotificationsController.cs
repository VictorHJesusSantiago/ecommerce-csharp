using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NotificationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetNotifications([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Notification retrieval is not configured.");
    }

    [HttpPost("{id:guid}/read")]
    public IActionResult MarkAsRead(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Notification updates are not configured.");
    }

    [HttpPost("read-all")]
    public IActionResult MarkAllAsRead()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Notification updates are not configured.");
    }

    [HttpGet("preferences")]
    public IActionResult GetPreferences()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Notification preferences are not configured.");
    }

    [HttpPut("preferences")]
    public IActionResult UpdatePreferences([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Notification preference updates are not configured.");
    }
}
