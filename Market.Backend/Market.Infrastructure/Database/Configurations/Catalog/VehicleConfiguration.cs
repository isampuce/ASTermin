namespace Market.Infrastructure.Database.Configurations.Catalog;

public class VehicleConfiguration : IEntityTypeConfiguration<VehicleEntity>
{
    public void Configure(EntityTypeBuilder<VehicleEntity> builder)
    {
        builder
            .ToTable("Vehicles");

        builder
            .Property(x => x.LicensePlate)
            .IsRequired()
            .HasMaxLength(VehicleEntity.Constraints.LicensePlateMaxLength);

        // A client cannot add the same license plate twice.
        builder
            .HasIndex(x => new { x.UserId, x.LicensePlate })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.VehicleModel)
            .WithMany()
            .HasForeignKey(x => x.VehicleModelId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}