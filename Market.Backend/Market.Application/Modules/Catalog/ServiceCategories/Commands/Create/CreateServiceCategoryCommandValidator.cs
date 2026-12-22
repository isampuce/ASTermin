namespace Market.Application.Modules.Catalog.ServiceCategories.Commands.Create;

public sealed class CreateServiceCategoryCommandValidator
    : AbstractValidator<CreateServiceCategoryCommand>
{
    public CreateServiceCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv je obavezan.")
            .MaximumLength(ServiceCategoryEntity.Constraints.NameMaxLength)
            .WithMessage($"Naziv može imati najviše {ServiceCategoryEntity.Constraints.NameMaxLength} znakova.");
    }
}