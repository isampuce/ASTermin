using Market.Domain.Common;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Represents the booking rules of the workshop. The table has only one record.
/// </summary>
public class WorkshopSettingsEntity : BaseEntity
{
    /// <summary>
    /// Part of the price that is paid when booking.
    /// </summary>
    public int DepositPercent { get; set; }

    /// <summary>
    /// The deposit is refunded if the booking is cancelled at least this many hours before it starts.
    /// </summary>
    public int RefundDeadlineHours { get; set; }

    /// <summary>
    /// Local time when reminders for the next day are sent.
    /// </summary>
    public TimeOnly ReminderTime { get; set; }

    /// <summary>
    /// An unpaid booking is cancelled after this many minutes.
    /// </summary>
    public int UnpaidExpiryMinutes { get; set; }

    public static class Constraints
    {
        public const int MinDepositPercent = 1;
        public const int MaxDepositPercent = 100;
        public const int MaxRefundDeadlineHours = 168;
        public const int MinUnpaidExpiryMinutes = 5;
        public const int MaxUnpaidExpiryMinutes = 1440;
    }
}