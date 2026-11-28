namespace QuickBite.Api.Application.DTOs;

public record CreateOrderItemDto(
    Guid ProductId,
    [Range(1, int.MaxValue)] int Quantity,
    List<Guid>? RemovedIngredients,
    List<Guid>? AddedIngredients);

public record CreateOrderDto(
    [EnumDataType(typeof(OrderType))] OrderType OrderType,
    [MaxLength(500)] string? DeliveryAddress,
    [Required, MinLength(1)] List<CreateOrderItemDto> Items);

public record UpdateOrderStatusDto(
    [EnumDataType(typeof(OrderStatus))] OrderStatus Status);

public record OrderListDto(
    Guid Id,
    OrderType OrderType,
    OrderStatus Status,
    decimal TotalAmount,
    DateTime CreatedAt);

public record OrderDetailDto(
    Guid Id,
    string CustomerFullName,
    string CustomerEmail,
    OrderType OrderType,
    string? Address,
    OrderStatus Status,
    DateTime CreatedAt,
    decimal Subtotal,
    decimal DiscountPercentage,
    decimal DiscountAmount,
    decimal DeliveryFee,
    decimal TotalAmount,
    List<OrderLineDto> Items);

public record OrderLineDto(
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice,
    List<OrderIngredientDto> Ingredients);

public record OrderIngredientDto(
    string Name,
    decimal PriceDifference,
    bool IsAdded);
