using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Forum.Domain.Entities;
using Forum.Application.Interfaces;

namespace Forum.Infrastructure.Repositories
{
    public class DiscussionThreadRepository(ForumDbContext context) : Repository<DiscussionThread>(context), IDiscussionThreadRepository
    {
        public override async Task<DiscussionThread?> GetByIdAsync(Guid threadId, CancellationToken ct = default)
            => await _context.DiscussionThreads.FindAsync(threadId, ct);

        public IQueryable<DiscussionThread> Query() => _context.DiscussionThreads.AsQueryable();
    }
}
