using Forum.Application.Features.Post.DTOs;
using Forum.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Forum.Application.Features.Post.Queries.Get;

public class GetPostQueryHandler(IPostRepository repository, IUserRepository userRepository) : IRequestHandler<GetPostQuery, PostDto?>
{
    public async Task<PostDto?> Handle(GetPostQuery request, CancellationToken ct)
    {
        var post = await repository.Query()
            .Where(p => p.PostId == request.PostId)
            .Select(p => new
            {
                p.PostId,
                p.Content,
                p.CreatedAt,
                p.ThreadId,
                p.UserId,
                CommentCount = p.Comments.Count
            })
            .FirstOrDefaultAsync(ct);
        
        if (post == null)
            return null;
        
        var userNames = await userRepository.GetUserNamesByIdAsync(new[] { post.UserId }, ct);
        
        return new PostDto(
            post.PostId,
            post.Content,
            post.CreatedAt,
            post.ThreadId,
            post.UserId,
            userNames.GetValueOrDefault(post.UserId, ""),
            post.CommentCount);
    }
}