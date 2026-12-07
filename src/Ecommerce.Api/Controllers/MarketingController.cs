using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class MarketingController : ControllerBase
{
    [HttpPost("coupons/validate")]
    public IActionResult ValidateCoupon([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Coupon validation is not configured.");
    }

    [HttpGet("banners")]
    public IActionResult GetBanners([FromQuery] string position = null)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Marketing banners are not configured.");
    }

    [HttpPost("newsletter/subscribe")]
    public IActionResult SubscribeNewsletter([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Newsletter subscriptions are not configured.");
    }

    [HttpPost("newsletter/unsubscribe")]
    public IActionResult UnsubscribeNewsletter([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Newsletter subscriptions are not configured.");
    }

    [HttpGet("promotions/active")]
    public IActionResult GetActivePromotions()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Promotions are not configured.");
    }
}
