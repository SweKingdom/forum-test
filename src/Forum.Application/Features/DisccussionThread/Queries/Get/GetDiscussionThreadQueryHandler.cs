using Forum.Application.Features.DisccussionThread.DTOs;
using Forum.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Forum.Application.Features.DisccussionThread.Queries.Get;

public class GetDiscussionThreadQueryHandler(IDiscussionThreadRepository repository, IUserRepository userRepository)
    : IRequestHandler<GetDiscussionThreadQuery, DiscussionThreadDto?>
{
    public async Task<DiscussionThreadDto?> Handle(GetDiscussionThreadQuery request, CancellationToken ct)
    {
        var thread = await repository.Query()
            .Where(t => t.ThreadId == request.ThreadId)
            .Select(t => new
            {
                t.ThreadId,
                t.Title,
                t.Status,
                t.CreatedAt,
                t.CategoryId,
                CategoryName = t.Category.Name,
                t.UserId,
                PostCount = t.Posts.Count
            })
            .FirstOrDefaultAsync(ct);
        if (thread == null)
            return null;
        
        var userNames = await userRepository.GetUserNamesByIdAsync(new[] { thread.UserId }, ct);
        
        return new DiscussionThreadDto(
            thread.ThreadId,
            thread.Title,
            thread.Status,
            thread.CreatedAt,
            thread.CategoryId,
            thread.CategoryName,
            thread.UserId,
            userNames.GetValueOrDefault(thread.UserId, ""),
            thread.PostCount);
    }
}