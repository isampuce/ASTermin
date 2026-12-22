namespace Market.Infrastructure.Database.Configurations.Catalog;

public class VehicleModelConfiguration : IEntityTypeConfiguration<VehicleModelEntity>
{
    public void Configure(EntityTypeBuilder<VehicleModelEntity> builder)
    {
        builder
            .ToTable("VehicleModels");

        builder
            .Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(VehicleModelEntity.Constraints.NameMaxLength);

        // The same model name can exist, but only for a different make.
        builder
            .HasIndex(x => new { x.VehicleMakeId, x.Name })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .HasOne(x => x.VehicleMake)
            .WithMany()
            .HasForeignKey(x => x.VehicleMakeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}