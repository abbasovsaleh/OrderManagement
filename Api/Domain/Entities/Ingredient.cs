namespace QuickBite.Api.Domain.Entities;

public class Ingredient : BaseEntity
{
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public List<ProductIngredient> Products { get; set; } = [];
}
