using MediatR;

namespace Forum.Application.Features.Comment.Commands.Update;

public record UpdateCommentCommand(Guid CommentId, string Content, Guid RequestingUserId, bool IsAdmin) : IRequest;