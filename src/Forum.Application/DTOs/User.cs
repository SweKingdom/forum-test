using Forum.Domain.Entities;

namespace Forum.Application.DTOs;

public record RegisterUserDto(
    string UserName,
    string Email,
    string Password
);

public record LoginUserDto(
    string Email,
    string Password
);

public record UserDto(
    int UserId,
    string UserName,
    Role Role
);

public record UserProfileDto(
    int UserId,
    string UserName,
    DateTime CreatedAt,
    DateTime LastSeen
);