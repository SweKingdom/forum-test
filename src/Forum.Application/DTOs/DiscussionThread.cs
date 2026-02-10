
using Forum.Domain.Entities;

namespace Forum.Application.DTOs;

public record CreateThreadDto(
    string Title,
    int CategoryId
);

public record UpdateThreadStatusDto(
    int ThreadId,
    Status Status
);

public record ThreadListItemDto(
    int ThreadId,
    string Title,
    Status Status,
    DateTime CreatedAt,
    string UserName,
    int PostCount
);

public record ThreadDetailsDto(
    int ThreadId,
    string Title,
    Status Status,
    DateTime CreatedAt,
    string CategoryName,
    string UserName,
    IReadOnlyList<PostDto> Posts
);