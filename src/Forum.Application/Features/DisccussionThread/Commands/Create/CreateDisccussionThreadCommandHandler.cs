using Forum.Application.Interfaces;
using Forum.Domain.Entities;
using MediatR;

namespace Forum.Application.Features.DisccussionThread.Commands.Create;

public class CreateDiscussionThreadCommandHandler(IDiscussionThreadRepository repository) : IRequestHandler<CreateDiscussionThreadCommand, Guid>
{
    public async Task<Guid> Handle(CreateDiscussionThreadCommand cmd, CancellationToken ct)
    {
        var thread = new DiscussionThread
        {
            Title = cmd.Title,
            CategoryId = cmd.CategoryId,
            UserId = cmd.UserId,
            Status = Status.Open,
            CreatedAt = DateTime.UtcNow
        };
        
        await repository.AddAsync(thread, ct);
        
        await repository.SaveChangesAsync(ct);

        return thread.ThreadId;
    }
}