using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Forum.Domain;
using Forum.Application.Interfaces;
using Forum.Domain.Entities;

namespace Forum.Infrastructure.Repositories
{
    public class CategoryRepository(ForumDbContext context) : Repository<Category>(context), ICategoryRepository
    {
        public override async Task<Category?> GetByIdAsync(Guid catId, CancellationToken ct = default) => await _context.Categories.FindAsync([catId], ct);
    }
}
