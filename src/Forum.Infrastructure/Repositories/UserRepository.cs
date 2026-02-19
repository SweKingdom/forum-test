using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Forum.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Forum.Infrastructure.Repositories
{
    public class UserRepository(ForumDbContext context) : IUserRepository 
    {
        public async Task<Dictionary<Guid, string>> GetUserNamesByIdAsync(IEnumerable<Guid> userIds, CancellationToken ct = default)
        {
            var ids = userIds.Distinct().ToList();

            return await context.Users.Where(u => ids.Contains(u.Id))
                                      .ToDictionaryAsync(u => u.Id, u => u.UserName ?? "", ct);
        }
    }
}
