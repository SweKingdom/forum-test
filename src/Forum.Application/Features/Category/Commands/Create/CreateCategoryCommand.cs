using MediatR;

namespace Forum.Application.Features.Category.Commands.Create;

public record CreateCategoryCommand(string Name, string Description) : IRequest<Guid>;

