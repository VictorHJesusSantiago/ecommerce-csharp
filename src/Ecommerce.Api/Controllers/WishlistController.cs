using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WishlistController : ControllerBase
{
    [HttpGet]
    public IActionResult GetWishlist()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Wishlist retrieval is not configured.");
    }

    [HttpPost("items")]
    public IActionResult AddToWishlist([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Wishlist updates are not configured.");
    }

    [HttpDelete("items/{productId:guid}")]
    public IActionResult RemoveFromWishlist(Guid productId)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Wishlist updates are not configured.");
    }
}
