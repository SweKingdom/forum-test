using Forum.Domain.Entities;
using MediatR;

namespace Forum.Application.Features.DisccussionThread.Commands.Update;

public record UpdateDiscussionThreadCommand(Guid ThreadId, string Title, Status Status, Guid RequestingUserId, bool IsAdmin) : IRequest;