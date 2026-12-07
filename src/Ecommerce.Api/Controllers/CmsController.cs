using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CmsController : ControllerBase
{
    [HttpGet("pages/{slug}")]
    public IActionResult GetPage(string slug)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "CMS pages are not configured.");
    }

    [HttpGet("pages")]
    public IActionResult GetPages()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "CMS pages are not configured.");
    }

    [HttpGet("navigation")]
    public IActionResult GetNavigation()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "CMS menus are not configured.");
    }

    [HttpGet("settings")]
    public IActionResult GetSettings()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "CMS settings are not configured.");
    }

    [HttpGet("media/{id:guid}")]
    public IActionResult GetMedia(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "CMS media is not configured.");
    }
}
