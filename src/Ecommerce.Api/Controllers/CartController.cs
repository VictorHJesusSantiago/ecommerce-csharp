using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartController : ControllerBase
{
    [HttpGet]
    public IActionResult GetCart()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Cart operations are not configured.");
    }

    [HttpPost("items")]
    public IActionResult AddToCart([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Cart operations are not configured.");
    }

    [HttpPut("items/{itemId:guid}")]
    public IActionResult UpdateCartItem(Guid itemId, [FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Cart operations are not configured.");
    }

    [HttpDelete("items/{itemId:guid}")]
    public IActionResult RemoveFromCart(Guid itemId)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Cart operations are not configured.");
    }

    [HttpPost("clear")]
    public IActionResult ClearCart()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Cart operations are not configured.");
    }
}
