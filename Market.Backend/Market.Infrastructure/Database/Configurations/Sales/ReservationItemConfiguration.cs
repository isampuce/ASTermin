using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class ReservationItemConfiguration : IEntityTypeConfiguration<ReservationItemEntity>
{
    public void Configure(EntityTypeBuilder<ReservationItemEntity> builder)
    {
        builder
            .ToTable("ReservationItems");

        builder
            .Property(x => x.ServiceName)
            .HasMaxLength(ServiceEntity.Constraints.NameMaxLength);

        builder
            .HasOne(x => x.Reservation)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(x => x.Service)
            .WithMany()
            .HasForeignKey(x => x.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}