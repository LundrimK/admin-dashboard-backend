using backend.Application.Features.Permissions.Queries;
using MediatR;

namespace backend.Api.Endpoints
{
    public static class PermissionEndpoints
    {
        public static IEndpointRouteBuilder MapPermissionEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/v1/permissions")
                           .WithTags("Permissions");

            // GET all permissions
            group.MapGet("/", async (ISender mediator, CancellationToken cancellationToken) =>
            {
                var result = await mediator.Send(new GetPermissionsQuery(), cancellationToken);
                return result.IsSuccess
                    ? Results.Ok(result.Value)
                    : Results.Problem(detail: result.Error.Description, statusCode: 500);
            })
            .WithName("GetPermissions")
            .WithOpenApi();

            return app;
        }
    }
}
