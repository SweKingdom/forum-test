using Forum.Application.Features.Comment.Queries.List;
using Forum.Application.Features.Comment.Queries.Get;
using Forum.Application.Features.Comment.Commands.Create;
using Forum.Application.Features.Comment.Commands.Update;
using Forum.Application.Features.Comment.Commands.Delete;
using MediatR;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;

namespace Forum.Web.Endpoints;

public static class CommentEndpoints
{
    public static void MapCommentEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/forum.web/comments").WithTags("Comments");

        group.MapGet("/", async (Guid? postId, IMediator mediator) =>
        {
            var comments = await mediator.Send(new ListCommentQuery(postId));
            return Results.Ok(comments);
        });

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var comment = await mediator.Send(new GetCommentQuery(id));
            return comment is not null ? Results.Ok(comment) : Results.NotFound();
        });

        group.MapPost("/", async (CreateCommentCommand cmd, IMediator mediator) =>
        {
            var id = await mediator.Send(cmd);
            return Results.Created($"/forum.web/comments/{id}", new { id });
        }).RequireAuthorization(); // Any user-type can create a post

        group.MapPut("/{id:guid}", async (Guid id, UpdateCommentRequest req,
        ClaimsPrincipal user, IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = user.IsInRole("Admin");

            var cmd = new UpdateCommentCommand(id, req.Content, userId, isAdmin);
            await mediator.Send(cmd);
            return Results.NoContent();
        }).RequireAuthorization();

        group.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal user, IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = user.IsInRole("Admin");

            await mediator.Send(new DeleteCommentCommand(id, userId, isAdmin));
            return Results.NoContent();
        }).RequireAuthorization();
    }
    
    public record UpdateCommentRequest(string Content);
}