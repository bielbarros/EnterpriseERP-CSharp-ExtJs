using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Auth.Application.Services.Interfaces;
using Kripton.Erp.Modules.Auth.Domain.Entities;
using Kripton.Erp.Modules.Auth.Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Kripton.Erp.Modules.Auth.Infra.Services
{
    public class JwtTokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly IUserRepository _userRepository;

        public JwtTokenService(IConfiguration config, IUserRepository userRepository)
        {
            _config = config;
            _userRepository = userRepository;
        }

        public Task<(string token, DateTime expiresAt)> GenerateAccessTokenAsync(User user)
        {
            var key = _config["Jwt:Key"];
            var issuer = _config["Jwt:Issuer"];
            var audience = _config["Jwt:Audience"];
            var expiryMinutes = int.Parse(_config["Jwt:AccessTokenMinutes"] ?? "15");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("tenant_id", user.TenantId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            }
            .Union(user.Roles.Select(r => new Claim(ClaimTypes.Role, r.Name)));

            var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return Task.FromResult((tokenString, expiresAt));
        }

        public async Task<string> GenerateRefreshTokenAsync(User user, string device = null)
        {
            // refresh token generation: cryptographically random string
            var refresh = Convert.ToBase64String(Guid.NewGuid().ToByteArray()) + Guid.NewGuid().ToString("N");
            var token = new Domain.Entities.RefreshToken
            {
                Token = refresh,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(30) // configurável
            };

            await _userRepository.AddRefreshTokenAsync(token);
            await _userRepository.SaveChangesAsync();
            return refresh;
        }

        public async Task<bool> ValidateRefreshTokenAsync(string refreshToken)
        {
            var stored = await _userRepository.GetRefreshTokenAsync(refreshToken);
            if (stored == null) return false;
            if (stored.RevokedAt != null) return false;
            if (stored.ExpiresAt < DateTime.UtcNow) return false;
            return true;
        }

        public async Task RevokeRefreshTokenAsync(string refreshToken)
        {
            var stored = await _userRepository.GetRefreshTokenAsync(refreshToken);
            if (stored == null) return;
            stored.RevokedAt = DateTime.UtcNow;
            await _userRepository.RevokeRefreshTokenAsync(stored);
            await _userRepository.SaveChangesAsync();
        }
    }
}

