using System.Security.Claims;
using Forum.Application.Features.DisccussionThread.Commands.Create;
using Forum.Application.Features.DisccussionThread.Commands.Update;
using Forum.Application.Features.DisccussionThread.Commands.Delete;
using Forum.Application.Features.DisccussionThread.Queries.Get;
using Forum.Application.Features.DisccussionThread.Queries.List;
using MediatR;
using Forum.Domain.Entities;

namespace Forum.Web.Endpoints;

public static class ThreadEndpoints
{
    public static void MapDiscussionThreadEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/forum.web/threads").WithTags("Threads");

        group.MapGet("/", async (Guid? catId, IMediator mediator) =>
        {
            var threads = await mediator.Send(new ListDiscussionThreadsQuery(catId));
            return Results.Ok(threads);
        });

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var thread = await mediator.Send(new GetDiscussionThreadQuery(id));

            return thread != null ? Results.Ok(thread) : Results.NotFound();
        });

        group.MapPost("/", async (CreateDiscussionThreadCommand cmd, IMediator mediator) =>
        {
            var id = await mediator.Send(cmd);
            return Results.Created($"/forum.web/threads/{id}", new { id });
        }).RequireAuthorization(); // Any user may create a thread

        group.MapPut("/{id:guid}", async (Guid id, UpdateThreadRequest req, ClaimsPrincipal user, IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = user.IsInRole("Admin");

            var cmd = new UpdateDiscussionThreadCommand(id, req.Title, req.Status, userId, isAdmin);
            await mediator.Send(cmd);
            return Results.NoContent();
        }).RequireAuthorization();

        group.MapDelete("/{id:guid}", async (Guid id, ClaimsPrincipal user, IMediator mediator) =>
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = user.IsInRole("Admin");

            await mediator.Send(new DeleteDiscussionThreadCommand(id, userId, isAdmin));
            return Results.NoContent();
        }).RequireAuthorization(); // Todo: soft delete??
    }

    public record UpdateThreadRequest(string Title, Status Status);
}