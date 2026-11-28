namespace QuickBite.Api.Domain.Configurations;

public class ProductIngredientConfiguration : IEntityTypeConfiguration<ProductIngredient>
{
    public void Configure(EntityTypeBuilder<ProductIngredient> builder)
    {
        builder.HasIndex(productIngredient => new
            {
                productIngredient.ProductId,
                productIngredient.IngredientId
            })
            .IsUnique();

        builder.Property(productIngredient => productIngredient.Price)
            .HasPrecision(10, 2);

        builder.HasOne(productIngredient => productIngredient.Product)
            .WithMany(product => product.Ingredients)
            .HasForeignKey(productIngredient => productIngredient.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(productIngredient => productIngredient.Ingredient)
            .WithMany(ingredient => ingredient.Products)
            .HasForeignKey(productIngredient => productIngredient.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
