using backend.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Application.Common.Interfaces
{
    public interface IRoleRepository
    {
        Task<List<Role>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<int> GetUserCountAsync(Guid roleId, CancellationToken cancellationToken = default);
    }
}
