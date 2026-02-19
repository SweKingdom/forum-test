using Forum.Application.Features.Comment.DTOs;
using Forum.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Forum.Application.Features.Comment.Queries.Get;

public class GetCommentQueryHandler(ICommentRepository repository, IUserRepository userRepository) : IRequestHandler<GetCommentQuery, CommentDto?>
{
    public async Task<CommentDto?> Handle(GetCommentQuery request, CancellationToken ct)
    {
        var comment = await repository.Query()
            .Where(c => c.CommentId == request.CommentId)
            .Select(c => new
            {
                c.CommentId,
                c.Content,
                c.CreatedAt,
                c.PostId,
                c.UserId,
                c.ParentCommentId
            })
            .FirstOrDefaultAsync(ct);

        if (comment == null)
            return null;

        var userNames = await userRepository.GetUserNamesByIdAsync(new[] { comment.UserId }, ct);
        
        return new CommentDto(
            comment.CommentId,
            comment.Content,
            comment.CreatedAt,
            comment.PostId,
            comment.UserId,
            userNames.GetValueOrDefault(comment.UserId, ""),
            comment.ParentCommentId);
    }
}