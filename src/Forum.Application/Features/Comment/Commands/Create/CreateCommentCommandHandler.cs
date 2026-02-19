using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Comment.Commands.Create;

public class CreateCommentCommandHandler(ICommentRepository repository) : IRequestHandler<CreateCommentCommand, Guid>
{
    public async Task<Guid> Handle(CreateCommentCommand cmd, CancellationToken ct)
    {
        var comment = new Domain.Entities.Comment
        {
            Content = cmd.Content,
            PostId = cmd.PostId,
            UserId = cmd.UserId,
            ParentCommentId = cmd.ParentCommentId
        };
        
        await repository.AddAsync(comment, ct);
        
        await repository.SaveChangesAsync(ct);
        
        return comment.CommentId;
    }
}