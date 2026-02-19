using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Forum.Domain.Entities;
using Forum.Application.Interfaces;

namespace Forum.Infrastructure.Repositories
{
    public class PostRepository(ForumDbContext context) : Repository<Post>(context), IPostRepository
    {
        public override async Task<Post?> GetByIdAsync(Guid postId, CancellationToken ct = default)
            => await _context.Posts.FindAsync([postId], ct);

        public IQueryable<Post> Query() => _context.Posts.AsQueryable();
    }
    
}
