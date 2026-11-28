namespace QuickBite.Api.Application.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Creates an order for the signed-in customer.</summary>
    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderDto request, CancellationToken cancellationToken)
    {
        try
        {
            var order = await orderService.Create(UserId, request, cancellationToken);
            var response = new OrderListDto(
                order.Id, order.OrderType, order.Status, order.TotalAmount, order.CreatedAt);

            return CreatedAtAction(nameof(GetById), new { id = order.Id }, response);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    /// <summary>Returns the customer's orders or all orders for an administrator.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] OrderStatus? status,
        [FromQuery] OrderType? type,
        CancellationToken cancellationToken)
    {
        if (from.HasValue && to.HasValue && from > to)
            return BadRequest(new { message = "from tarixi to tarixindən sonra ola bilməz." });

        Guid? userId = null;
        if (!User.IsInRole("Admin"))
        {
            userId = UserId;
        }
        var orders = await orderService.GetOrders(userId, from, to, status, type, cancellationToken);
        return Ok(orders);
    }

    /// <summary>Returns an order owned by the customer or any order for an administrator.</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        Guid? userId = null;
        if (!User.IsInRole("Admin"))
        {
            userId = UserId;
        }
        var order = await orderService.GetDetails(id, userId, cancellationToken);
        if (order is null)
            return NotFound(new { message = "Sifariş tapılmadı." });

        return Ok(order);
    }

    /// <summary>Cancels the signed-in customer's pending order.</summary>
    [Authorize(Roles = "Customer")]
    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await orderService.Cancel(UserId, id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    /// <summary>Changes an order to its next permitted status.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        UpdateOrderStatusDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            await orderService.ChangeStatus(id, request.Status, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }
}
