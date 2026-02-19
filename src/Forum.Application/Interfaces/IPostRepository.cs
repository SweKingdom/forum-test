using Forum.Domain.Entities;

namespace Forum.Application.Interfaces;

public interface IPostRepository : IRepository<Post>
{
    IQueryable<Post> Query();
}