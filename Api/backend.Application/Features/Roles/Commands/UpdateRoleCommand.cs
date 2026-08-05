using backend.Domain.Entities;
using backend.Domain.Entities.Identity;
using backend.Shared.Results;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace backend.Application.Features.Roles.Commands;

public record UpdateRoleCommand(
    Guid Id,
    string Name,
    string Description,
    List<string> Permissions
) : IRequest<Result>;

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}

public class UpdateRoleCommandHandler(
    RoleManager<Role> roleManager,
    IHttpContextAccessor httpContextAccessor)
    : IRequestHandler<UpdateRoleCommand, Result>
{
    public async Task<Result> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        // 1. Extract Tenant ID from JWT
        var tenantIdClaim = httpContextAccessor.HttpContext?.User.FindFirst("tenantId")?.Value;
        if (string.IsNullOrEmpty(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var currentTenantId))
        {
            return Result.Failure(new AppError("Auth.MissingTenant", "Tenant ID is missing from your session."));
        }

        // 2. Find the Role
        var role = await roleManager.FindByIdAsync(request.Id.ToString());
        if (role is null)
            return Result.Failure(new AppError("Role.NotFound", "Role not found."));

        // 3. 🔒 TENANT ISOLATION CHECK
        if (role.TenantId != currentTenantId)
        {
            // Return NotFound instead of Forbidden to prevent ID enumeration attacks
            return Result.Failure(new AppError("Role.NotFound", "Role not found."));
        }

        // 4. Prevent editing system roles
        if (role.IsSystem)
            return Result.Failure(new AppError("Role.SystemRole", "Cannot modify a system role."));

        role.Name = request.Name;
        role.Description = request.Description;

        var result = await roleManager.UpdateAsync(role);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(new AppError("Role.UpdateFailed", errors));
        }

        return Result.Success();
    }
}