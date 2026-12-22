namespace Market.Infrastructure.Database.Configurations.Catalog;

public class VehicleMakeConfiguration : IEntityTypeConfiguration<VehicleMakeEntity>
{
    public void Configure(EntityTypeBuilder<VehicleMakeEntity> builder)
    {
        builder
            .ToTable("VehicleMakes");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(VehicleMakeEntity.Constraints.NameMaxLength);

        builder
            .HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}