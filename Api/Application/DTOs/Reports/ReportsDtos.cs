namespace QuickBite.Api.Application.DTOs;

public record SalesReportResponseDto(
    int TotalOrderCount,
    int CompletedOrderCount,
    int CancelledOrderCount,
    int ActiveOrderCount,
    decimal TotalRevenue,
    decimal AverageOrderAmount);

public record BestSellingProductDto(
    string ProductName,
    int TotalSoldQuantity);
