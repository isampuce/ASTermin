namespace Market.Infrastructure.Database.Configurations.Catalog;

public class WorkshopSettingsConfiguration : IEntityTypeConfiguration<WorkshopSettingsEntity>
{
    public void Configure(EntityTypeBuilder<WorkshopSettingsEntity> builder)
    {
        builder
            .ToTable("WorkshopSettings");
    }
}