using backend.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Application.Common.Interfaces
{
    public record JwtResult(string AccessToken, DateTime Expiration);

    public interface IJwtProvider
    {
        Task<JwtResult> GenerateAccessToken(User user);
        Task<string> GenerateRefreshToken();
    }
}
