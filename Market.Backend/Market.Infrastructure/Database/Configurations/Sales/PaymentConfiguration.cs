using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class PaymentConfiguration : IEntityTypeConfiguration<PaymentEntity>
{
    public void Configure(EntityTypeBuilder<PaymentEntity> builder)
    {
        builder
            .ToTable("Payments");

        builder
            .Property(x => x.StripeSessionId)
            .HasMaxLength(PaymentEntity.Constraints.StripeIdMaxLength);

        builder
            .Property(x => x.StripePaymentIntentId)
            .HasMaxLength(PaymentEntity.Constraints.StripeIdMaxLength);

        builder
            .HasIndex(x => x.StripeSessionId)
            .IsUnique();

        builder
            .HasOne(x => x.Reservation)
            .WithMany(x => x.Payments)
            .HasForeignKey(x => x.ReservationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .Property(x => x.ExchangeRate)
            .HasPrecision(
                ExchangeRateEntity.Constraints.RatePrecision,
                ExchangeRateEntity.Constraints.RateScale);

        builder
            .HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}