namespace Forum.Application.Features.Comment.DTOs;

public record CommentDto(Guid CommentId, string Content, DateTime CreatedAt, Guid PostId, Guid UserId, string UserName, Guid? ParentCommentId);