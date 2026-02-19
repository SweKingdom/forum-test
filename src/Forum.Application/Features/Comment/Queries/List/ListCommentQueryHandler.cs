using Forum.Application.Features.Comment.DTOs;
using Forum.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Forum.Application.Features.Comment.Queries.List;

public class ListCommentQueryHandler(ICommentRepository repository, IUserRepository userRepository) : IRequestHandler<ListCommentQuery, List<CommentDto>>
{
    public async Task<List<CommentDto>> Handle(ListCommentQuery request, CancellationToken ct)
    {
        var query = repository.Query();
        
        if (request.PostId.HasValue)
            query = query.Where(c => c.PostId == request.PostId.Value);
        
        var comments = await query
            .OrderBy(c => c.CreatedAt)
            .Select(c => new
            {
                c.CommentId,
                c.Content,
                c.CreatedAt,
                c.PostId,
                c.UserId,
                c.ParentCommentId
            })
            .ToListAsync(ct);
        
        var userNames = await userRepository.GetUserNamesByIdAsync(comments.Select(c => c.UserId), ct);
        
        return comments.Select(c => new CommentDto(
            c.CommentId,
            c.Content,
            c.CreatedAt,
            c.PostId,
            c.UserId,
            userNames.GetValueOrDefault(c.UserId, ""),
            c.ParentCommentId)).ToList();
        
    }
}