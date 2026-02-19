using FluentValidation;

namespace Forum.Application.Features.Comment.Commands.Create;

public class CreateCommentCommandValidator : AbstractValidator<CreateCommentCommand>
{
    public CreateCommentCommandValidator()
    {

        RuleFor(comment => comment.Content).NotEmpty();


        RuleFor(comment => comment.PostId).NotEmpty();


        RuleFor(comment => comment.UserId).NotEmpty();
    }
}