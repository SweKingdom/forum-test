using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.DisccussionThread.Commands.Delete;

public class DeleteDiscussionThreadCommandHandler(IDiscussionThreadRepository repository) : IRequestHandler<DeleteDiscussionThreadCommand>
{
    public async Task Handle(DeleteDiscussionThreadCommand cmd, CancellationToken ct)
    {
        var thread = await repository.GetByIdAsync(cmd.ThreadId, ct);
        if (thread == null)
            throw new KeyNotFoundException($"Thread with id {cmd.ThreadId} does not exist.");
        
        if (thread.UserId != cmd.RequestingUserId && !cmd.IsAdmin)
            throw new UnauthorizedAccessException("You can only delete your own threads.");
        
        repository.Remove(thread);
        
        await repository.SaveChangesAsync(ct);
    }
}