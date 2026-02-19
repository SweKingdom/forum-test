using FluentValidation;

namespace Forum.Application.Features.Post.Commands.Update;

public class UpdatePostCommandValidator : AbstractValidator<UpdatePostCommand>
{
    public UpdatePostCommandValidator()
    {
        RuleFor(post => post.PostId).NotEmpty();
        
        RuleFor(post => post.Content).NotEmpty().MaximumLength(5000);
    }
}