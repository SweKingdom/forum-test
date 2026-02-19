using System.Security.Claims;
using Forum.Application.Features.Post.Commands.Create;
using Forum.Application.Features.Post.Commands.Delete;
using Forum.Application.Features.Post.Commands.Update;
using Forum.Application.Features.Post.Queries.Get;
using Forum.Application.Features.Post.Queries.List;
using MediatR;

namespace Forum.Web.Endpoints;

public static class PostEndpoints
{
    public static void MapPostEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/forum.web/posts").WithTags("Posts");

        group.MapGet("/", async (Guid threadId, IMediator mediator) =>
        {
            var posts = await mediator.Send(new ListPostsQuery(threadId));
            return Results.Ok(posts); // 200 ok List
        });

        // Get
        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var post = await mediator.Send(new GetPostQuery(id));
            return post != null ? Results.Ok(post) : Results.NotFound();
        });
        
        //Post
        group.MapPost("/", async (CreatePostCommand cmd, IMediator mediator) =>
        {
            var id = await mediator.Send(cmd);
            return Results.Created($"/forum.web/posts/{id}", new { id }); // 201 Created
        }).RequireAuthorization();
        
        // Put
        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdatePostRequest req,
            ClaimsPrincipal user,
            IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            var isAdmin = user.IsInRole("Admin");
            
            var cmd = new UpdatePostCommand(id, req.content, userId, isAdmin);
            await mediator.Send(cmd);
            return Results.NoContent();
        }).RequireAuthorization();
        
        // Delete
        group.MapDelete("/{id:guid}", async (
            Guid id,
            ClaimsPrincipal user,
            IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = user.IsInRole("Admin");

            await mediator.Send(new DeletePostCommand(id, userId, isAdmin));
            return Results.NoContent();
        }).RequireAuthorization();

    }
}

public record UpdatePostRequest(string content);