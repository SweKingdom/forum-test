using MediatR;

namespace Forum.Application.Features.Comment.Commands.Create;

public record CreateCommentCommand(string Content, Guid PostId, Guid UserId, Guid? ParentCommentId) : IRequest<Guid>;