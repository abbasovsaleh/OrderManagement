namespace QuickBite.Api.Domain.Entities;

public class OrderItemIngredient : BaseEntity
{
    public Guid OrderItemId { get; set; }
    public OrderItem? OrderItem { get; set; }
    public Guid IngredientId { get; set; }
    public string IngredientName { get; set; } = "";
    public decimal PriceDifference { get; set; }
    public bool IsAdded { get; set; }
}
