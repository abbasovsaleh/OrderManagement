namespace QuickBite.Api.Domain.Configurations;

public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.Property(ingredient => ingredient.Name)
            .IsRequired()
            .HasMaxLength(120);
    }
}
