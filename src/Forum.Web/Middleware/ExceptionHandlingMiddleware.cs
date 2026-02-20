using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Forum.Web.Middleware
{
    public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (ValidationException ex)
            {
                var errors = ex.Errors.GroupBy(e => e.PropertyName)
                                      .ToDictionary(
                                          g => g.Key,
                                          g => g.Select(e => e.ErrorMessage).ToArray());

                var problem = new ProblemDetails
                {
                    Title = "Validation failed",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = "One or more validation errors occured.",
                    Extensions = { ["errors"] = errors }
                };

                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(problem);
            }
            catch (UnauthorizedAccessException ex)
            {
                var problem = new ProblemDetails
                {
                    Title = "Unauthorized",
                    Status = StatusCodes.Status401Unauthorized,
                    Detail = ex.Message
                };

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(problem);
            }
            catch (KeyNotFoundException ex)
            {
                var problem = new ProblemDetails
                {
                    Title = "Not found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = ex.Message
                };

                context.Response.StatusCode = StatusCodes.Status404NotFound;
                await context.Response.WriteAsJsonAsync(problem);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception");

                var problem = new ProblemDetails
                {
                    Title = "Internal server error",
                    Status = StatusCodes.Status500InternalServerError,
                    Detail = "An unexpected error occured."
                };

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(problem);
            }
        }
    }
    
}
