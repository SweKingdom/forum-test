using Forum.Application.Features.Post.DTOs;
using Forum.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Forum.Application.Features.Post.Queries.List;

public class ListPostsQueryHandler(IPostRepository repository, IUserRepository userRepository) : IRequestHandler<ListPostsQuery, List<PostDto>>
{
    public async Task<List<PostDto>> Handle(ListPostsQuery request, CancellationToken ct)
    {
        var posts = await repository.Query()
            .Where(p => p.ThreadId == request.ThreadId)
            .OrderBy(p => p.CreatedAt)
            .Select(p => new
            {
                p.PostId,
                p.Content,
                p.CreatedAt,
                p.ThreadId,
                p.UserId,
                CommentCount = p.Comments.Count
            })
            .ToListAsync(ct);
        
        var userNames = await userRepository.GetUserNamesByIdAsync(posts.Select(p => p.UserId), ct);
        
        return posts.Select(p => new PostDto(
            p.PostId,
            p.Content,
            p.CreatedAt,
            p.ThreadId,
            p.UserId,
            userNames.GetValueOrDefault(p.UserId, ""),
            p.CommentCount)).ToList();
    }
}