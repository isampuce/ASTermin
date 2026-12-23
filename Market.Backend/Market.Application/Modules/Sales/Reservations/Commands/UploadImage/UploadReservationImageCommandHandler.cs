using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Reservations.Commands.UploadImage;

public sealed class UploadReservationImageCommandHandler(
    IAppDbContext context,
    IAppCurrentUser currentUser,
    IFileStorage fileStorage)
    : IRequestHandler<UploadReservationImageCommand, int>
{
    private const string FolderName = "reservations";

    public async Task<int> Handle(UploadReservationImageCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId
            ?? throw new MarketUnauthorizedException("Korisnik nije prijavljen.");

        // Clients can add images only to their own reservations
        var reservation = await context.Reservations
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == request.ReservationId && x.UserId == userId, ct);

        if (reservation is null)
            throw new MarketNotFoundException("Rezervacija nije pronađena.");

        const int maxImages = ReservationImageEntity.Constraints.MaxImagesPerReservation;

        if (reservation.Images.Count >= maxImages)
            throw new MarketConflictException($"Rezervacija može imati najviše {maxImages} slika.");

        // The validator has already checked that the file is an image
        var contentType = ImageFileSignature.DetectContentType(request.Content)!;
        var extension = ImageFileSignature.GetFileExtension(contentType);

        using var content = new MemoryStream(request.Content);
        var imageUrl = await fileStorage.SaveAsync(content, FolderName, extension, ct);

        var image = new ReservationImageEntity
        {
            ReservationId = reservation.Id,
            ImageUrl = imageUrl
        };

        context.ReservationImages.Add(image);

        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch
        {
            // Without a row in the database nobody would use this file
            await fileStorage.DeleteAsync(imageUrl, CancellationToken.None);
            throw;
        }

        return image.Id;
    }
}