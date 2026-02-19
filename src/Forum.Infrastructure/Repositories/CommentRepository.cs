using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Forum.Domain.Entities;
using Forum.Application.Interfaces;

namespace Forum.Infrastructure.Repositories
{
    public class CommentRepository(ForumDbContext context) : Repository<Comment>(context), ICommentRepository
    {
        public override async Task<Comment?> GetByIdAsync(Guid comId, CancellationToken ct = default) => await _context.Comments.FindAsync([comId], ct);

        public IQueryable<Comment> Query() => _context.Comments.AsQueryable();
    }
}
