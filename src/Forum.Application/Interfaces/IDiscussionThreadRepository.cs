using Forum.Domain.Entities;

namespace Forum.Application.Interfaces;

public interface IDiscussionThreadRepository : IRepository<DiscussionThread>
{
    IQueryable<DiscussionThread> Query();
}