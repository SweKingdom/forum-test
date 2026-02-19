using MediatR;

namespace Forum.Application.Features.DisccussionThread.Commands.Create;

public record CreateDiscussionThreadCommand(string Title, Guid CategoryId, Guid UserId) : IRequest<Guid>;