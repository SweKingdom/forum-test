namespace Forum.Application.Features.Post.DTOs;

public record PostDto(
    Guid PostId,
    string Content,
    DateTime CreatedAt,
    Guid ThreadId,
    Guid UserId,
    string UserName,
    int CommentCount);