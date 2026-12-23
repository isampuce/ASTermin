namespace Market.Infrastructure.Database.Configurations.Catalog;

public class MechanicConfiguration : IEntityTypeConfiguration<MechanicEntity>
{
    public void Configure(EntityTypeBuilder<MechanicEntity> builder)
    {
        builder
            .ToTable("Mechanics");

        builder
            .Property(x => x.Phone)
            .HasMaxLength(MechanicEntity.Constraints.PhoneMaxLength);

        builder
            .Property(x => x.Specialization)
            .HasMaxLength(MechanicEntity.Constraints.SpecializationMaxLength);

        builder
            .Property(x => x.BookingVersion)
            .IsConcurrencyToken();

        // One user account can belong to only one mechanic.
        builder
            .HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}