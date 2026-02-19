using FluentValidation;

namespace Forum.Application.Features.DisccussionThread.Commands.Update;

public class UpdateDiscussionThreadCommandValidator : AbstractValidator<UpdateDiscussionThreadCommand>
{
    public UpdateDiscussionThreadCommandValidator()
    {
        RuleFor(thread => thread.ThreadId).NotEmpty();
        
        RuleFor(thread => thread.Title).NotEmpty().MaximumLength(150);
    }
}