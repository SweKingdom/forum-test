namespace Forum.Application.DTOs;

public record CreateCommentDto(
    int PostId,
    string Content,
    int? ParentCommentId
);

public record UpdateCommentDto(
    int CommentId,
    string Content
);

public record CommentDto(
    int CommentId,
    string Content,
    DateTime CreatedAt,
    string UserName,
    IReadOnlyList<CommentDto> Replies
);