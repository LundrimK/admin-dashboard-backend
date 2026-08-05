using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Shared.Results
{
    public record AppError(string Code, string Description)
    {
        public static readonly AppError None = new(string.Empty, string.Empty);
        public static readonly AppError NullValue = new("Error.NullValue", "The specified result value is null.");
    }
}
