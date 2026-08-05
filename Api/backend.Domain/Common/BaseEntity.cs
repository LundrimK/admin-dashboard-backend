using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Domain.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();
    }
}
