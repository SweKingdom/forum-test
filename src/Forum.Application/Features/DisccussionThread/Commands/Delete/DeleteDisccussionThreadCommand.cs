using MediatR;

namespace Forum.Application.Features.DisccussionThread.Commands.Delete;

public record DeleteDiscussionThreadCommand(Guid ThreadId, Guid RequestingUserId, bool IsAdmin) : IRequest;