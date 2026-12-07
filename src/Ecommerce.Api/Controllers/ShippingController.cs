using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShippingController : ControllerBase
{
    [HttpPost("rates")]
    public IActionResult GetShippingRates([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Shipping rates are not configured.");
    }

    [HttpGet("track/{trackingNumber}")]
    public IActionResult TrackShipment(string trackingNumber)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Shipment tracking is not configured.");
    }

    [HttpPost("estimate")]
    public IActionResult EstimateShipping([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Shipping estimates are not configured.");
    }
}
