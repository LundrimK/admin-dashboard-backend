using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Application.Feature.Permissions.DTOs
{
    public record PermissionDto(
    Guid Id,
    string Name,
    string Key,
    string Group,
    string Description
);
}
