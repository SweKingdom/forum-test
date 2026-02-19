using Forum.Application.Features.Post.DTOs;
using MediatR;

namespace Forum.Application.Features.Post.Queries.Get;

public record GetPostQuery(Guid PostId) : IRequest<PostDto?>;