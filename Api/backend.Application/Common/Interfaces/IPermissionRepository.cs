using backend.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Application.Common.Interfaces
{
    public interface IPermissionRepository
    {
        Task<List<Permission>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<List<Permission>> GetByKeysAsync(List<string> keys, CancellationToken cancellationToken = default);
    }
}
