namespace QuickBite.Api.Domain.Entities;

public class ProductIngredient : BaseEntity
{
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    public Guid IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }
    public decimal Price { get; set; }
    public bool IsDefault { get; set; }
    public bool IsRemovable { get; set; }
    public bool IsRequired { get; set; }
}
