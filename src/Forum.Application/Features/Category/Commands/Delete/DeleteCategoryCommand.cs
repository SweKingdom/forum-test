using MediatR;

namespace Forum.Application.Features.Category.Commands.Delete;

public record DeleteCategoryCommand(Guid CategoryId) : IRequest;