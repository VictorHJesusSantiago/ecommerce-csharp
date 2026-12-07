using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PaymentsController : ControllerBase
{
    [HttpPost("process")]
    public IActionResult ProcessPayment([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Payment processing is not configured.");
    }

    [HttpPost("refund/{transactionId:guid}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Refund(Guid transactionId, [FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Refund processing is not configured.");
    }

    [HttpGet("transactions/{id:guid}")]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult GetTransaction(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Transaction lookup is not configured.");
    }

    [HttpPost("webhooks/stripe")]
    public IActionResult StripeWebhook()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Stripe webhook verification is not configured.");
    }

    [HttpPost("webhooks/paypal")]
    public IActionResult PayPalWebhook()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "PayPal webhook verification is not configured.");
    }
}
