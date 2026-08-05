using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Domain.Entities.Identity
{
    public class Role : IdentityRole<Guid>
    {
        public string Description { get; set; } = string.Empty;
        public Guid TenantId { get; set; }
        public bool IsSystem { get; set; }

        public Tenant Tenant { get; set; } = null!;
    }
}
