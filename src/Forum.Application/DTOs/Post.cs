namespace Forum.Application.DTOs;

public record CreatePostDto(
    int ThreadId,
    string Content
);

public record UpdatePostDto(
    int PostId,
    string Content
);

public record PostDto(
    int PostId,
    string Content,
    DateTime CreatedAt,
    string UserName,
    IReadOnlyList<CommentDto> Comments
);