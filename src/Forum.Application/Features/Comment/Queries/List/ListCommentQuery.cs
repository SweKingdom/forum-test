using Forum.Application.Features.Comment.DTOs;
using MediatR;

namespace Forum.Application.Features.Comment.Queries.List;

public record ListCommentQuery(Guid? PostId = null) : IRequest<List<CommentDto>>;