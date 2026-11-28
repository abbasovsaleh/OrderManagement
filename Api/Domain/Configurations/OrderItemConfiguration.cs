namespace QuickBite.Api.Domain.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(item => item.ProductName)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(item => item.UnitPrice)
            .HasPrecision(10, 2);

        builder.Property(item => item.TotalPrice)
            .HasPrecision(10, 2);

        builder.HasOne(item => item.Order)
            .WithMany(order => order.Items)
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(item => item.Product)
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
