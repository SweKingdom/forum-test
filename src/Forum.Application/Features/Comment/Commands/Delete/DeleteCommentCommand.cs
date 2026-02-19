using MediatR;

namespace Forum.Application.Features.Comment.Commands.Delete;

public record DeleteCommentCommand(Guid CommentId, Guid RequestingUserId, bool IsAdmin) : IRequest;