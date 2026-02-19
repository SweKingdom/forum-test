namespace Forum.Application.Interfaces;

public interface IUserRepository
{
    Task<Dictionary<Guid, string>> GetUserNamesByIdAsync(IEnumerable<Guid> userIds, CancellationToken ct = default);
}