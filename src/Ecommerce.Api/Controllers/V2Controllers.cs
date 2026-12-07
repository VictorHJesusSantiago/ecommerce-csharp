using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Ecommerce.Application.Wrappers;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/v2/[controller]")]
[ApiVersion("2.0")]
[AllowAnonymous]
public class ProductsV2Controller : ControllerBase
{
    private readonly ILogger<ProductsV2Controller> _logger;

    public ProductsV2Controller(ILogger<ProductsV2Controller> logger) => _logger = logger;

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public IActionResult GetProducts()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "The V2 product catalog is not configured.");
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public IActionResult GetProduct(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "The V2 product catalog is not configured.");
    }
}

[ApiController]
[Route("api/v1/[controller]")]
[ApiVersion("1.0")]
public class PaymentController : ControllerBase
{
    private readonly ILogger<PaymentController> _logger;

    public PaymentController(ILogger<PaymentController> logger) => _logger = logger;

    [HttpPost("process")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public IActionResult ProcessPayment([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Payment processing is not configured.");
    }

    [HttpPost("refund")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public IActionResult ProcessRefund([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Refund processing is not configured.");
    }

    [HttpGet("methods")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public IActionResult GetPaymentMethods()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Payment methods are not configured.");
    }
}
