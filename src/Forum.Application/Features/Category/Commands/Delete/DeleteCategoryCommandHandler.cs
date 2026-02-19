using Forum.Application.Interfaces;
using MediatR;

namespace Forum.Application.Features.Category.Commands.Delete;

public class DeleteCategoryCommandHandler(ICategoryRepository repository) : IRequestHandler<DeleteCategoryCommand>
{
    public async Task Handle(DeleteCategoryCommand cmd, CancellationToken ct)
    {
        var category = await repository.GetByIdAsync(cmd.CategoryId, ct);
        
        if (category == null)
            throw new KeyNotFoundException($"Category with id {cmd.CategoryId} does not exist.");
        
        repository.Remove(category);
        
        await repository.SaveChangesAsync(ct);
    }
}