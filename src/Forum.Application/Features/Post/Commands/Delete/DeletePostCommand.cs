using MediatR;

namespace Forum.Application.Features.Post.Commands.Delete;

public record DeletePostCommand(Guid PostId, Guid RequestingUserId, bool IsAdmin) : IRequest;