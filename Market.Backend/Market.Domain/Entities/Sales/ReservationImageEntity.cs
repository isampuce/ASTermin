using Market.Domain.Common;

namespace Market.Domain.Entities.Sales;

/// <summary>
/// Photo of the problem, uploaded by the client.
/// </summary>
public class ReservationImageEntity : BaseEntity
{
    public int ReservationId { get; set; }
    public ReservationEntity? Reservation { get; set; }

    /// <summary>
    /// Relative URL, for example /uploads/reservations/3f2a.webp. The file is not stored in the database.
    /// </summary>
    public required string ImageUrl { get; set; }

    public static class Constraints
    {
        public const int ImageUrlMaxLength = 200;
        public const int MaxImagesPerReservation = 5;
    }
}