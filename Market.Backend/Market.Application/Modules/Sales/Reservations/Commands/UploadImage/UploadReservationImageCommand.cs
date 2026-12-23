namespace Market.Application.Modules.Sales.Reservations.Commands.UploadImage;

public sealed class UploadReservationImageCommand : IRequest<int>
{
    public const int MaxFileSizeBytes = 2 * 1024 * 1024;

    // The image plus the headers that the browser adds
    public const int MaxRequestSizeBytes = MaxFileSizeBytes + 64 * 1024;

    public int ReservationId { get; init; }
    public byte[] Content { get; init; } = [];
    public string ContentType { get; init; } = string.Empty;
}