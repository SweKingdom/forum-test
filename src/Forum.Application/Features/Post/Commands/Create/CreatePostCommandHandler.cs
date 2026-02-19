using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Post.Commands.Create;

public class CreatePostCommandHandler(IPostRepository repository) : IRequestHandler<CreatePostCommand, Guid>
{
    public async Task<Guid> Handle(CreatePostCommand cmd, CancellationToken ct)
    {
        var post = new Domain.Entities.Post
        {
            Content = cmd.Content,
            ThreadId = cmd.ThreadId,
            UserId = cmd.UserId,
            CreatedAt = DateTime.UtcNow
        };
        
        await repository.AddAsync(post, ct);
        
        await repository.SaveChangesAsync(ct);
        
        return post.PostId;
    }
}