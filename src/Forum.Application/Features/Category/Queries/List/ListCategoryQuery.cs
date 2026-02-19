using Forum.Application.Features.Category.DTOs;
using MediatR;

namespace Forum.Application.Features.Category.Queries.List;

public record ListCategoryQuery : IRequest<List<CategoryDto>>;