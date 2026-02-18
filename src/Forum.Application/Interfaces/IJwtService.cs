namespace Forum.Application.Interfaces;

public interface IJwtService
{
    Task<string> CreateAsync(Guid userId, string email, string userName, IList<string> roles);
}