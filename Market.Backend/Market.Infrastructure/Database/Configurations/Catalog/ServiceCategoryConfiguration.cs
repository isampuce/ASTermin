namespace Market.Infrastructure.Database.Configurations.Catalog;

public class ServiceCategoryConfiguration : IEntityTypeConfiguration<ServiceCategoryEntity>
{
    public void Configure(EntityTypeBuilder<ServiceCategoryEntity> builder)
    {
        builder
            .ToTable("ServiceCategories");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(ServiceCategoryEntity.Constraints.NameMaxLength);

        builder
            .Property(x => x.IsEnabled)
            .IsRequired();

        builder
            .HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}