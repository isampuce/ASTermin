using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class ReservationConfiguration : IEntityTypeConfiguration<ReservationEntity>
{
    public void Configure(EntityTypeBuilder<ReservationEntity> builder)
    {
        builder
            .ToTable("Reservations");

        builder
            .Property(x => x.ReferenceNumber)
            .HasMaxLength(ReservationEntity.Constraints.ReferenceNumberMaxLength);

        builder
            .Property(x => x.ProblemDescription)
            .HasMaxLength(ReservationEntity.Constraints.ProblemDescriptionMaxLength);

        builder
            .HasIndex(x => x.ReferenceNumber)
            .IsUnique();

        // Used when checking if the mechanic is free
        builder
            .HasIndex(x => new { x.MechanicId, x.StartsAtUtc });

        builder
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Mechanic)
            .WithMany()
            .HasForeignKey(x => x.MechanicId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}