namespace QuickBite.Api.Domain.Configurations;

public class OrderItemIngredientConfiguration : IEntityTypeConfiguration<OrderItemIngredient>
{
    public void Configure(EntityTypeBuilder<OrderItemIngredient> builder)
    {
        builder.Property(ingredient => ingredient.IngredientName)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(ingredient => ingredient.PriceDifference)
            .HasPrecision(10, 2);

        builder.HasOne(ingredient => ingredient.OrderItem)
            .WithMany(item => item.Ingredients)
            .HasForeignKey(ingredient => ingredient.OrderItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
