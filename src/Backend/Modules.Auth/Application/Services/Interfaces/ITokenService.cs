using Kripton.Erp.Modules.Auth.Domain.Entities;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Auth.Application.Services.Interfaces
{
    public interface ITokenService
    {
        Task<(string token, System.DateTime expiresAt)> GenerateAccessTokenAsync(User user);
        Task<string> GenerateRefreshTokenAsync(User user, string device = null);
        Task<bool> ValidateRefreshTokenAsync(string refreshToken);
        Task RevokeRefreshTokenAsync(string refreshToken);
    }
}

