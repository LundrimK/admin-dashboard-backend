using backend.Application.Features.Auth.Commands.Login;
using backend.Application.Features.Auth.Commands.Register;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/auth")
                       .WithTags("Authentication");

        group.MapPost("/login", async (
            [FromBody] LoginCommand command,
            ISender mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(command, cancellationToken);

            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.Problem(
                    detail: result.Error.Description,
                    statusCode: StatusCodes.Status401Unauthorized);
        })
        .WithName("Login")
        .WithOpenApi();

        group.MapPost("/register", async (
            [FromBody] RegisterCommand command,
            ISender mediator,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Send(command, cancellationToken);

            return result.IsSuccess
                ? Results.Created(
                    $"/api/v1/users",
                    new { message = "Account created successfully." })
                : Results.Problem(
                    detail: result.Error.Description,
                    statusCode: StatusCodes.Status400BadRequest);
        })
        .WithName("Register")
        .WithOpenApi();

        return app;
    }
}