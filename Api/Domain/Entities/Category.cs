namespace QuickBite.Api.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public List<Product> Products { get; set; } = [];
}
