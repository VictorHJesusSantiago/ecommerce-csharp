using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    [HttpGet("products/{productId:guid}/reviews")]
    public IActionResult GetProductReviews(Guid productId, [FromQuery] int page = 1)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Review retrieval is not configured.");
    }

    [HttpPost("products/{productId:guid}/reviews")]
    public IActionResult CreateReview(Guid productId, [FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Review creation is not configured.");
    }

    [HttpPut("reviews/{id:guid}")]
    public IActionResult UpdateReview(Guid id, [FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Review updates are not configured.");
    }

    [HttpDelete("reviews/{id:guid}")]
    public IActionResult DeleteReview(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Review deletion is not configured.");
    }

    [HttpPost("reviews/{id:guid}/helpful")]
    public IActionResult VoteHelpful(Guid id, [FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Review voting is not configured.");
    }
}
