using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Post.Commands.Update;

public class UpdatePostCommandHandler(IPostRepository repository) : IRequestHandler<UpdatePostCommand>
{
    public async Task Handle(UpdatePostCommand cmd, CancellationToken ct)
    {
        var post = await repository.GetByIdAsync(cmd.PostId, ct);
        if (post == null)
            throw new KeyNotFoundException($"Post with id {cmd.PostId} does not exist.");
        
        if (post.UserId != cmd.RequestingUserId && !cmd.IsAdmin)
            throw new UnauthorizedAccessException("You can only edit your own posts.");
        post.Content = cmd.Content;
        
        await repository.SaveChangesAsync(ct);
    }
}