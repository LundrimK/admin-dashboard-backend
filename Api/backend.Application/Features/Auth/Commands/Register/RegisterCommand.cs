using backend.Application.Common.Interfaces;
using backend.Domain.Entities;
using backend.Domain.Entities.Identity;
using backend.Shared.Results;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace backend.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string Name, string Email, string Password) : IRequest<Result>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MinimumLength(2);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
    }
}

public class RegisterCommandHandler(
    UserManager<User> userManager,
    RoleManager<Role> roleManager,
    ITenantRepository tenantRepository)
    : IRequestHandler<RegisterCommand, Result>
{
    public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            return Result.Failure(new AppError("Auth.EmailExists", "An account with this email already exists."));

        // 1. Create Tenant (SaaS Onboarding)
        var tenant = new Tenant { Name = $"{request.Name}'s Workspace", Slug = request.Email.Split('@')[0] };
        await tenantRepository.AddAsync(tenant, cancellationToken);

        // 2. Create User
        var user = new User
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.Name,
            TenantId = tenant.Id
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
            return Result.Failure(new AppError("Auth.CreationFailed", errors));
        }

        // 3. Assign Default Admin Role
        const string adminRoleName = "Admin";
        if (!await roleManager.RoleExistsAsync(adminRoleName))
        {
            await roleManager.CreateAsync(new Role { Name = adminRoleName, Description = "System Administrator", IsSystem = true, TenantId = tenant.Id });
        }

        await userManager.AddToRoleAsync(user, adminRoleName);

        return Result.Success();
    }
}