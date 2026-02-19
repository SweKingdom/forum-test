using Forum.Application.Features.Comment.DTOs;
using MediatR;

namespace Forum.Application.Features.Comment.Queries.Get;

public record GetCommentQuery(Guid CommentId) : IRequest<CommentDto>;