using Forum.Application.Features.Category.Commands.Create;
using Forum.Application.Features.Category.Commands.Delete;
using Forum.Application.Features.Category.Commands.Update;
using Forum.Application.Features.Category.Queries.Get;
using Forum.Application.Features.Category.Queries.List;
using MediatR;

namespace Forum.Web.Endpoints;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/forum.web/categories").WithTags("Categories");

        group.MapGet("/", async (IMediator mediator) =>
        {
            var categories = await mediator.Send(new ListCategoryQuery());
            return Results.Ok(categories);
        });

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var category = await mediator.Send(new GetCategoryQuery(id));
            return category is not null ? Results.Ok(category) : Results.NotFound();
        });

        group.MapPost("/", async (CreateCategoryCommand cmd, IMediator mediator) =>
        {
            var id = await mediator.Send(cmd);
            return Results.Created($"/forum.web/categories/{id}", new { id });
        }).RequireAuthorization("Admin");

        group.MapPut("/{id:guid}", async (Guid id, UpdateCategoryCommand cmd, IMediator mediator) =>
        {
            if (id != cmd.CategoryId)
            {
                return Results.BadRequest();
            }
            await mediator.Send(cmd);
            return Results.NoContent();
        }).RequireAuthorization("Admin");

        group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteCategoryCommand(id));
            return Results.NoContent();
        }).RequireAuthorization("Admin");
    }
}