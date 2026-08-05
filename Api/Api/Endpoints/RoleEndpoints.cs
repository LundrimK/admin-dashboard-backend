using MediatR;
using Microsoft.AspNetCore.Mvc;
using backend.Application.Features.Roles.Queries;
using backend.Application.Features.Roles.Commands;

namespace backend.Api.Endpoints;

public static class RoleEndpoints
{
    public static IEndpointRouteBuilder MapRoleEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/roles")
                       .WithTags("Roles");

        // GET all roles
        group.MapGet("/", async (ISender mediator, CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new GetRolesQuery(), cancellationToken);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.Problem(detail: result.Error.Description, statusCode: 500);
        })
        .WithName("GetRoles")
        .WithOpenApi();

        // POST create role
        group.MapPost("/", async (
            [FromBody] CreateRoleCommand command,
            ISender mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(command, cancellationToken);
            return result.IsSuccess
                ? Results.Created("/api/v1/roles", new { message = "Role created successfully." })
                : Results.Problem(detail: result.Error.Description, statusCode: 400);
        })
        .WithName("CreateRole")
        .WithOpenApi();

        // PUT update role
        group.MapPut("/{id:guid}", async (
            Guid id,
            [FromBody] UpdateRoleRequest request,
            ISender mediator,
            CancellationToken cancellationToken) =>
        {
            var command = new UpdateRoleCommand(id, request.Name, request.Description, request.Permissions);
            var result = await mediator.Send(command, cancellationToken);
            return result.IsSuccess
                ? Results.Ok(new { message = "Role updated successfully." })
                : Results.Problem(detail: result.Error.Description, statusCode: 400);
        })
        .WithName("UpdateRole")
        .WithOpenApi();

        // DELETE role
        group.MapDelete("/{id:guid}", async (
            Guid id,
            ISender mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(new DeleteRoleCommand(id), cancellationToken);
            return result.IsSuccess
                ? Results.Ok(new { message = "Role deleted successfully." })
                : Results.Problem(detail: result.Error.Description, statusCode: 400);
        })
        .WithName("DeleteRole")
        .WithOpenApi();

        return app;
    }
}

public record UpdateRoleRequest(string Name, string Description, List<string> Permissions);