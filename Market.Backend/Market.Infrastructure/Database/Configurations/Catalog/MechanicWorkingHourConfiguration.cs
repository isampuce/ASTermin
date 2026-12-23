namespace Market.Infrastructure.Database.Configurations.Catalog;

public class MechanicWorkingHourConfiguration : IEntityTypeConfiguration<MechanicWorkingHourEntity>
{
    public void Configure(EntityTypeBuilder<MechanicWorkingHourEntity> builder)
    {
        builder
            .ToTable("MechanicWorkingHours");

        // A mechanic has only one shift per day.
        builder
            .HasIndex(x => new { x.MechanicId, x.DayOfWeek })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder
            .HasOne(x => x.Mechanic)
            .WithMany(x => x.WorkingHours)
            .HasForeignKey(x => x.MechanicId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}