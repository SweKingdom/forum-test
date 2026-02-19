using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Post.Commands.Delete;

public class DeletePostCommandHandler(IPostRepository repository) : IRequestHandler<DeletePostCommand>
{
    public async Task Handle(DeletePostCommand cmd, CancellationToken ct)
    {
        var post = await repository.GetByIdAsync(cmd.PostId, ct);
        if (post == null)
            throw new KeyNotFoundException($"Post with id {cmd.PostId} does not exist.");
        
        if (post.UserId != cmd.RequestingUserId && !cmd.IsAdmin)
            throw new UnauthorizedAccessException("You can only delete your own posts.");
        
        repository.Remove(post);
        
        await repository.SaveChangesAsync(ct);
    }
}