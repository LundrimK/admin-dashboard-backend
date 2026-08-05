using backend.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Application.Common.Interfaces
{
    public interface ITenantRepository
    {
        Task AddAsync(Tenant tenant, CancellationToken cancellationToken = default);
    }
}
