namespace QuickBite.Api.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal BasePrice { get; set; }
    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }
    public bool IsActive { get; set; } = true;
    public List<ProductIngredient> Ingredients { get; set; } = [];
}
