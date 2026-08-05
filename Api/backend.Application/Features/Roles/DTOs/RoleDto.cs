using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Application.Feature.Roles.DTOs
{
    public record RoleDto(
    Guid Id,
    string Name,
    string Description,
    int UserCount,
    List<string> Permissions,
    bool IsSystem
);
}
