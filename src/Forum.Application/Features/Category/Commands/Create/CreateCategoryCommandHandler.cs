using Forum.Application.Interfaces;
using Forum.Domain.Entities;
using MediatR;

namespace Forum.Application.Features.Category.Commands.Create;

public class CreateCategoryCommandHandler(ICategoryRepository repository) : IRequestHandler<CreateCategoryCommand, Guid>
{
    public async Task<Guid> Handle(CreateCategoryCommand cmd, CancellationToken ct)
    {
        var category = new Domain.Entities.Category
        {
            Name = cmd.Name,
            Description = cmd.Description
        };
        
        await repository.AddAsync(category, ct);

        await repository.SaveChangesAsync(ct);

        return category.CategoryId;
    }
}