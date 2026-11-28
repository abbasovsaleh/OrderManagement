namespace QuickBite.Api.Domain.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(order => order.DeliveryAddress)
            .HasMaxLength(500);

        builder.Property(order => order.Subtotal)
            .HasPrecision(10, 2);

        builder.Property(order => order.DiscountPercentage)
            .HasPrecision(5, 2);

        builder.Property(order => order.DiscountAmount)
            .HasPrecision(10, 2);

        builder.Property(order => order.DeliveryFee)
            .HasPrecision(10, 2);

        builder.Property(order => order.TotalAmount)
            .HasPrecision(10, 2);

        builder.HasOne(order => order.User)
            .WithMany(user => user.Orders)
            .HasForeignKey(order => order.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
