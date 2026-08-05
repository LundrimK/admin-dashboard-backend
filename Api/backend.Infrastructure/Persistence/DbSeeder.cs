using backend.Domain.Entities;
using backend.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace backend.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<Role>>();
        var logger = serviceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            // Run migrations
            await context.Database.MigrateAsync();
            logger.LogInformation("Database migrations applied successfully.");

            // 1. Seed Tenant
            var tenant = await context.Tenants.FirstOrDefaultAsync();
            if (tenant is null)
            {
                tenant = new Tenant
                {
                    Name = "NorthLine HQ",
                    Slug = "northline"
                };
                context.Tenants.Add(tenant);
                await context.SaveChangesAsync();
                logger.LogInformation("Default tenant created.");
            }

            // 2. Seed Permissions
            var permissions = new List<Permission>
            {
                new() { Name = "View Users", Key = "users.read", Group = "Users", Description = "Can view user list" },
                new() { Name = "Create Users", Key = "users.create", Group = "Users", Description = "Can create new users" },
                new() { Name = "Edit Users", Key = "users.edit", Group = "Users", Description = "Can edit existing users" },
                new() { Name = "Delete Users", Key = "users.delete", Group = "Users", Description = "Can delete users" },
                new() { Name = "View Roles", Key = "roles.read", Group = "Roles", Description = "Can view roles" },
                new() { Name = "Create Roles", Key = "roles.create", Group = "Roles", Description = "Can create roles" },
                new() { Name = "Edit Roles", Key = "roles.edit", Group = "Roles", Description = "Can edit roles" },
                new() { Name = "Delete Roles", Key = "roles.delete", Group = "Roles", Description = "Can delete roles" },
                new() { Name = "View Audit Log", Key = "audit.read", Group = "Audit", Description = "Can view audit logs" },
                new() { Name = "Manage Settings", Key = "settings.manage", Group = "Settings", Description = "Can manage system settings" },
            };

            foreach (var perm in permissions)
            {
                if (!await context.Permissions.AnyAsync(p => p.Key == perm.Key))
                {
                    context.Permissions.Add(perm);
                }
            }
            await context.SaveChangesAsync();
            logger.LogInformation("Permissions seeded.");

            // 3. Seed Roles
            var roles = new List<Role>
            {
                new() { Name = "Super Admin", Description = "Full system access", IsSystem = true, TenantId = tenant.Id },
                new() { Name = "Tenant Admin", Description = "Tenant-level admin", IsSystem = true, TenantId = tenant.Id },
                new() { Name = "Manager", Description = "Department manager", IsSystem = false, TenantId = tenant.Id },
                new() { Name = "User", Description = "Standard user", IsSystem = false, TenantId = tenant.Id },
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role.Name!))
                {
                    await roleManager.CreateAsync(role);
                }
            }
            logger.LogInformation("Roles seeded.");

            // 4. Seed Admin User
            var adminEmail = "alex.morgan@company.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser is null)
            {
                adminUser = new User
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Alex Morgan",
                    TenantId = tenant.Id,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "password123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Super Admin");
                    logger.LogInformation("Admin user created: {Email}", adminEmail);
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    logger.LogError("Failed to create admin user: {Errors}", errors);
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during database seeding.");
            throw;
        }
    }
}