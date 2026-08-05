using backend.Application.Common.Interfaces;
using backend.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Infrastructure.Persistence.Repositories
{
    public class TenantRepository(ApplicationDbContext context) : ITenantRepository
    {
        public async Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default)
        {
            context.Tenants.Add(tenant);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
