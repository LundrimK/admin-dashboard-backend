using backend.Domain.Entities;
using backend.Domain.Entities.Identity;
using backend.Shared.Results;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http; // 👈 ADD THIS
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;    // 👈 ADD THIS

namespace backend.Application.Features.Roles.Commands;

public record CreateRoleCommand(
    string Name,
    string Description,
    List<string> Permissions
) : IRequest<Result>;

public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public class CreateRoleCommandHandler(
    RoleManager<Role> roleManager,
    IHttpContextAccessor httpContextAccessor) // 👈 INJECT THIS
    : IRequestHandler<CreateRoleCommand, Result>
{
    public async Task<Result> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var exists = await roleManager.RoleExistsAsync(request.Name);
        if (exists)
            return Result.Failure(new AppError("Role.Exists", $"Role '{request.Name}' already exists."));

        // 👇 GET THE REAL TENANT ID FROM THE JWT TOKEN
        var tenantIdClaim = httpContextAccessor.HttpContext?.User.FindFirst("tenantId")?.Value;

        if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
        {
            return Result.Failure(new AppError("Auth.MissingTenant", "Tenant ID is missing from your session. Please log in again."));
        }

        var role = new Role
        {
            Name = request.Name,
            Description = request.Description,
            IsSystem = false,
            TenantId = tenantId // 👈 USE THE REAL TENANT ID!
        };

        var result = await roleManager.CreateAsync(role);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(new AppError("Role.CreationFailed", errors));
        }

        return Result.Success();
    }
}