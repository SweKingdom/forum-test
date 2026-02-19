using MediatR;

namespace Forum.Application.Features.Post.Commands.Create;

public record CreatePostCommand(string Content, Guid ThreadId, Guid UserId) : IRequest<Guid>;