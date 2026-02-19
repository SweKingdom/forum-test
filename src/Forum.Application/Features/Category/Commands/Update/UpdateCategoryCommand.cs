using MediatR;

namespace Forum.Application.Features.Category.Commands.Update;

public record UpdateCategoryCommand(Guid CategoryId, string Name, string Description) : IRequest;