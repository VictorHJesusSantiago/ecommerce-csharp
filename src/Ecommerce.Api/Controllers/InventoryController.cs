using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Ecommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Manager")]
public class InventoryController : ControllerBase
{
    [HttpGet("stock/{productId:guid}")]
    public IActionResult GetStock(Guid productId)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Inventory lookup is not configured.");
    }

    [HttpPost("stock/check")]
    public IActionResult CheckStock([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Stock checks are not configured.");
    }

    [HttpGet("warehouses")]
    public IActionResult GetWarehouses()
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Warehouse lookup is not configured.");
    }

    [HttpGet("warehouses/{id:guid}")]
    public IActionResult GetWarehouse(Guid id)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Warehouse lookup is not configured.");
    }

    [HttpPost("stock/adjust")]
    public IActionResult AdjustStock([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Stock adjustment is not configured.");
    }

    [HttpPost("stock/transfer")]
    public IActionResult TransferStock([FromBody] object request)
    {
        return Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Stock transfer is not configured.");
    }
}
