using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.DisccussionThread.Commands.Update;

public class UpdateDiscussionThreadCommandHandler(IDiscussionThreadRepository repository) : IRequestHandler<UpdateDiscussionThreadCommand>
{
    public async Task Handle(UpdateDiscussionThreadCommand cmd, CancellationToken ct)
    {
        var thread = await repository.GetByIdAsync(cmd.ThreadId, ct);
        
        if (thread == null)
            throw new KeyNotFoundException($"Thread with id {cmd.ThreadId} does not exist.");
        
        if (thread.UserId != cmd.RequestingUserId && !cmd.IsAdmin)
            throw new UnauthorizedAccessException("You can only edit your own threads.");
        
        thread.Title = cmd.Title;
        thread.Status = cmd.Status;
        
        await repository.SaveChangesAsync(ct);
    }
}