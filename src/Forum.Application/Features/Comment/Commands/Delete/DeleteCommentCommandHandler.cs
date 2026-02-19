using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Comment.Commands.Delete;

public class DeleteCommentCommandHandler(ICommentRepository repository) : IRequestHandler<DeleteCommentCommand>
{
    public async Task Handle(DeleteCommentCommand cmd, CancellationToken ct)
    {
        var comment = await repository.GetByIdAsync(cmd.CommentId, ct);
        if (comment == null)
            throw new KeyNotFoundException($"Comment with id {cmd.CommentId} does not exist.");
        
        if (comment.UserId != cmd.RequestingUserId && !cmd.IsAdmin)
            throw new UnauthorizedAccessException("You can only delete your own comments.");
        
        repository.Remove(comment);

        await repository.SaveChangesAsync(ct);
    }
}