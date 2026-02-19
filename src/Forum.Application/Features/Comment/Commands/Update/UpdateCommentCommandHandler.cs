using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Comment.Commands.Update;

public class UpdateCommentCommandHandler(ICommentRepository repository) : IRequest<UpdateCommentCommand>
{
    public async Task Handle(UpdateCommentCommand cmd, CancellationToken ct)
    {
        var comment = await repository.GetByIdAsync(cmd.CommentId, ct);
        if (comment == null)
            throw new KeyNotFoundException($"Comment with id {cmd.CommentId} does not exist.");
        
        if (comment.UserId != cmd.RequestingUserId && !cmd.IsAdmin)
            throw new UnauthorizedAccessException("You can only edit your own comments.");
        
        comment.Content = cmd.Content;
        
        await repository.SaveChangesAsync(ct);
    }
}