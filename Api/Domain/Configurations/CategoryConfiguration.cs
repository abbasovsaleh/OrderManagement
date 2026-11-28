namespace QuickBite.Api.Domain.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(category => category.Name)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(category => category.Description)
            .HasMaxLength(500);
    }
}
