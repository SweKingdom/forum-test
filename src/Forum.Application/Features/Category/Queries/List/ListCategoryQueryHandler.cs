using Forum.Application.Features.Category.DTOs;
using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Category.Queries.List;

public class ListCategoryQueryHandler(ICategoryRepository repository) : IRequestHandler<ListCategoryQuery, List<CategoryDto>>
{
    public async Task<List<CategoryDto>> Handle(ListCategoryQuery request, CancellationToken ct)
    {
        var categories = await repository.GetAllAsync(ct);
        
        return categories
            .Select(category => new CategoryDto(category.CategoryId, category.Name, category.Description))
            .ToList();
    }
}