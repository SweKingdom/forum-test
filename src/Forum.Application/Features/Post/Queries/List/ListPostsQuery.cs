using Forum.Application.Features.Post.DTOs;
using MediatR;

namespace Forum.Application.Features.Post.Queries.List;

public record ListPostsQuery(Guid ThreadId) : IRequest<List<PostDto>>;