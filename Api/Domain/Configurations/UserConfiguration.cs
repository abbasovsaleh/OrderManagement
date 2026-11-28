namespace QuickBite.Api.Domain.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasIndex(user => user.Email)
            .IsUnique();

        builder.Property(user => user.Email)
            .IsRequired()
            .HasMaxLength(254);

        builder.Property(user => user.FullName)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(user => user.PasswordHash)
            .IsRequired();
    }
}
