using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Category.Commands.Update;

public class UpdateCategoryCommandHandler(ICategoryRepository repository) : IRequestHandler<UpdateCategoryCommand>
{
    public async Task Handle(UpdateCategoryCommand cmd, CancellationToken ct)
    {
        var category = await repository.GetByIdAsync(cmd.CategoryId, ct);
        
        if (category == null)
            throw new KeyNotFoundException($"Category with id {cmd.CategoryId} does not exist.");
        
        category.Name = cmd.Name;
        category.Description = cmd.Description;

        await repository.SaveChangesAsync(ct);
    }
}