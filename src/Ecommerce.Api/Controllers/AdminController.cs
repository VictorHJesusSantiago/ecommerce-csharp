using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    [HttpGet("dashboard")]
    public IActionResult GetDashboard()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Admin dashboard is not configured.");
    }

    [HttpGet("users")]
    public IActionResult GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "User administration is not configured.");
    }

    [HttpGet("users/{id:guid}")]
    public IActionResult GetUser(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "User administration is not configured.");
    }

    [HttpPut("users/{id:guid}/lock")]
    public IActionResult LockUser(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "User locking is not configured.");
    }

    [HttpPut("users/{id:guid}/unlock")]
    public IActionResult UnlockUser(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "User unlocking is not configured.");
    }

    [HttpGet("settings")]
    public IActionResult GetSettings()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Admin settings are not configured.");
    }

    [HttpPut("settings")]
    public IActionResult UpdateSettings([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Admin settings updates are not configured.");
    }
}
