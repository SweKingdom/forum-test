using Forum.Application.Features.Category.DTOs;
using MediatR;

namespace Forum.Application.Features.Category.Queries.Get;

public record GetCategoryQuery(Guid CategoryId) : IRequest<CategoryDto>;