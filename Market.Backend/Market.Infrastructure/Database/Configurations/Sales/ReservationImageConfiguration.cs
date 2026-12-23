using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class ReservationImageConfiguration : IEntityTypeConfiguration<ReservationImageEntity>
{
    public void Configure(EntityTypeBuilder<ReservationImageEntity> builder)
    {
        builder
            .ToTable("ReservationImages");

        builder
            .Property(x => x.ImageUrl)
            .HasMaxLength(ReservationImageEntity.Constraints.ImageUrlMaxLength);

        builder
            .HasOne(x => x.Reservation)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}