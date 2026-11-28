namespace QuickBite.Api.Application.Services;

/// <summary>Builds sales reports from completed orders and their item snapshots.</summary>
public class ReportService(IAppRepository repository) : IReportService
{
    /// <summary>Calculates order counts, completed revenue, and completed average order amount.</summary>
    public async Task<SalesReportResponseDto> GetSales(DateTime from, DateTime to, CancellationToken ct)
    {
        var start = from.ToUniversalTime();
        var end = to.ToUniversalTime();
        var summary = await repository.Query<Order>()
            .Where(order => order.CreatedAt >= start && order.CreatedAt <= end)
            .GroupBy(_ => 1)
            .Select(group => new
            {
                Total = group.Count(),
                Completed = group.Count(order => order.Status == OrderStatus.Completed),
                Cancelled = group.Count(order => order.Status == OrderStatus.Cancelled),
                Active = group.Count(order => order.Status == OrderStatus.Pending ||
                    order.Status == OrderStatus.Confirmed || order.Status == OrderStatus.Preparing ||
                    order.Status == OrderStatus.Ready),
                Revenue = group.Where(order => order.Status == OrderStatus.Completed)
                    .Sum(order => (decimal?)order.TotalAmount) ?? 0,
                Average = group.Where(order => order.Status == OrderStatus.Completed)
                    .Average(order => (decimal?)order.TotalAmount) ?? 0
            })
            .SingleOrDefaultAsync(ct);

        return summary is null
            ? new SalesReportResponseDto(0, 0, 0, 0, 0, 0)
            : new SalesReportResponseDto(summary.Total, summary.Completed, summary.Cancelled,
                summary.Active, summary.Revenue, Math.Round(summary.Average, 2));
    }

    /// <summary>Returns the five most sold product snapshots from completed orders.</summary>
    public async Task<List<BestSellingProductDto>> GetBestSellers(DateTime from, DateTime to, CancellationToken ct)
    {
        var start = from.ToUniversalTime();
        var end = to.ToUniversalTime();
        var summaries = await repository.Query<OrderItem>()
            .Where(item => item.Order!.Status == OrderStatus.Completed &&
                item.Order.CreatedAt >= start && item.Order.CreatedAt <= end)
            .GroupBy(item => item.ProductName)
            .Select(group => new { ProductName = group.Key, Quantity = group.Sum(item => item.Quantity) })
            .OrderByDescending(summary => summary.Quantity)
            .Take(5)
            .ToListAsync(ct);

        return summaries
            .Select(summary => new BestSellingProductDto(summary.ProductName, summary.Quantity))
            .ToList();
    }
}
