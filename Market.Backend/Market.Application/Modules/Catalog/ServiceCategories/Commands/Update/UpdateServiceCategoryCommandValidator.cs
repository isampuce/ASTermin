namespace Market.Application.Modules.Catalog.ServiceCategories.Commands.Update;

public sealed class UpdateServiceCategoryCommandValidator
    : AbstractValidator<UpdateServiceCategoryCommand>
{
    public UpdateServiceCategoryCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv je obavezan.")
            .MaximumLength(ServiceCategoryEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv može imati najviše {ServiceCategoryEntity.Constraints.NameMaxLength} znakova.");
    }
}