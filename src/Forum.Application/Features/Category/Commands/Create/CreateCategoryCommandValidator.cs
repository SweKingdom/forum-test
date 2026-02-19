using FluentValidation;

namespace Forum.Application.Features.Category.Commands.Create;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(category => category.Name)
            .NotNull()
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("Name cant be empty (max lenght 50 characters).");

        RuleFor(x => x.Description);    //TODO Add a requirement for maxlenght in Db etc.
    }
}