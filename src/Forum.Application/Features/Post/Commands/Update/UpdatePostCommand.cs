using MediatR;

namespace Forum.Application.Features.Post.Commands.Update;

public record UpdatePostCommand(Guid PostId, string Content, Guid RequestingUserId, bool IsAdmin) : IRequest;