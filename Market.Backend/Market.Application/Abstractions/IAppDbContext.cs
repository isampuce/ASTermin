using Market.Domain.Entities.Finance;
using Market.Domain.Entities.Sales;

namespace Market.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<ProductEntity> Products { get; }
    DbSet<ProductCategoryEntity> ProductCategories { get; }
    DbSet<ServiceCategoryEntity> ServiceCategories { get; }
    DbSet<ServiceEntity> Services { get; }
    DbSet<VehicleMakeEntity> VehicleMakes { get; }
    DbSet<VehicleModelEntity> VehicleModels { get; }
    DbSet<VehicleEntity> Vehicles { get; }
    DbSet<MechanicEntity> Mechanics { get; }
    DbSet<MechanicWorkingHourEntity> MechanicWorkingHours { get; }
    DbSet<WorkshopSettingsEntity> WorkshopSettings { get; }
    DbSet<PromotionEntity> Promotions { get; }
    DbSet<MarketUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }
    DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; }

    DbSet<OrderEntity> Orders{ get; }
    DbSet<OrderItemEntity> OrderItems { get; }
    DbSet<ReservationEntity> Reservations { get; }
    DbSet<ReservationItemEntity> ReservationItems { get; }
    DbSet<ReservationImageEntity> ReservationImages { get; }
    DbSet<PaymentEntity> Payments { get; }

    DbSet<CurrencyEntity> Currencies { get; }
    DbSet<ExchangeRateEntity> ExchangeRates { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}
