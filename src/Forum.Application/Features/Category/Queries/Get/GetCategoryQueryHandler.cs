using Forum.Application.Features.Category.DTOs;
using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Category.Queries.Get;

public class GetCategoryQueryHandler(ICategoryRepository repository) : IRequestHandler<GetCategoryQuery, CategoryDto?>
{
    public async Task<CategoryDto?> Handle(GetCategoryQuery request, CancellationToken ct)
    {
        var category = await repository.GetByIdAsync(request.CategoryId, ct);
        
        if (category ==  null)
            return null;
        
        return new CategoryDto(category.CategoryId, category.Name, category.Description);
    }
}