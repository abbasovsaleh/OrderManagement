namespace QuickBite.Api.Application.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Admin")]
public class ReportsController(IReportService reportService) : ControllerBase
{
    /// <summary>Returns sales counts and completed-order revenue for a date interval.</summary>
    [HttpGet("sales")]
    public async Task<IActionResult> GetSales(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        CancellationToken cancellationToken)
    {
        if (from > to)
            return BadRequest(new { message = "from tarixi to tarixindən sonra ola bilməz." });

        var report = await reportService.GetSales(from, to, cancellationToken);
        return Ok(report);
    }

    /// <summary>Returns the five best-selling products in completed orders.</summary>
    [HttpGet("best-selling-products")]
    public async Task<IActionResult> GetBestSellingProducts(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        CancellationToken cancellationToken)
    {
        if (from > to)
            return BadRequest(new { message = "from tarixi to tarixindən sonra ola bilməz." });

        var products = await reportService.GetBestSellers(from, to, cancellationToken);
        return Ok(products);
    }
}
