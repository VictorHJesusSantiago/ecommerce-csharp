using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UsersController : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public IActionResult Register([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "User registration is not configured.");
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public IActionResult Login([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "User authentication is not configured.");
    }

    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "User profiles are not configured.");
    }

    [HttpPut("profile")]
    public IActionResult UpdateProfile([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Profile updates are not configured.");
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public IActionResult RefreshToken([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Refresh tokens are not configured.");
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public IActionResult ForgotPassword([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Password recovery is not configured.");
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public IActionResult ResetPassword([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Password reset is not configured.");
    }
}
