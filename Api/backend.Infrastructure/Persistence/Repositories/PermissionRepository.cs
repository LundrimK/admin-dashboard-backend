using backend.Application.Common.Interfaces;
using backend.Domain.Entities;
using backend.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Infrastructure.Persistence.Repositories;

public class PermissionRepository(ApplicationDbContext context) : IPermissionRepository
{
    public async Task<List<Permission>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await context.Permissions
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Permission>> GetByKeysAsync(List<string> keys, CancellationToken cancellationToken = default)
    {
        return await context.Permissions
            .AsNoTracking()
            .Where(p => keys.Contains(p.Key))
            .ToListAsync(cancellationToken);
    }
}