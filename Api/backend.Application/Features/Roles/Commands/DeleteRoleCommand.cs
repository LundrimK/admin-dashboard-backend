using backend.Domain.Entities;
using backend.Domain.Entities.Identity;
using backend.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace backend.Application.Features.Roles.Commands;

public record DeleteRoleCommand(Guid Id) : IRequest<Result>;

public class DeleteRoleCommandHandler(
    RoleManager<Role> roleManager,
    IHttpContextAccessor httpContextAccessor)
    : IRequestHandler<DeleteRoleCommand, Result>
{
    public async Task<Result> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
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
            return Result.Failure(new AppError("Role.NotFound", "Role not found."));
        }

        // 4. Prevent deleting system roles
        if (role.IsSystem)
            return Result.Failure(new AppError("Role.SystemRole", "Cannot delete a system role."));

        var result = await roleManager.DeleteAsync(role);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(new AppError("Role.DeleteFailed", errors));
        }

        return Result.Success();
    }
}