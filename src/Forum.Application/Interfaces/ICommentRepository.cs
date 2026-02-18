using Forum.Domain.Entities;

namespace Forum.Application.Interfaces;

public interface ICommentRepository : IRepository<Comment>
{
    IQueryable<Comment> Query();
}