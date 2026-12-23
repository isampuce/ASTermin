namespace Market.Application.Modules.Sales.Reservations.Commands.UploadImage;

public sealed class UploadReservationImageCommandValidator : AbstractValidator<UploadReservationImageCommand>
{
    public UploadReservationImageCommandValidator()
    {
        // The type is checked by the first bytes of the file, because the client can send a false one
        RuleFor(x => x.Content)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Odaberite sliku.")
            .Must(x => x.Length <= UploadReservationImageCommand.MaxFileSizeBytes)
            .WithMessage("Slika može imati najviše 2 MB.")
            .Must((command, content) => string.Equals(
                ImageFileSignature.DetectContentType(content),
                command.ContentType,
                StringComparison.OrdinalIgnoreCase))
            .WithMessage("Fajl mora biti ispravna JPEG, PNG ili WEBP slika.")
            .OverridePropertyName("File");
    }
}