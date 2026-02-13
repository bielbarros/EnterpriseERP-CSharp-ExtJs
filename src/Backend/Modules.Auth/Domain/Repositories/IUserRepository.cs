using Kripton.Erp.Modules.Auth.Domain.Entities;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Kripton.Erp.Modules.Auth.Domain.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetByEmailAsync(string email);
        Task<User> GetByIdAsync(Guid id);
        Task<IEnumerable<User>> ListByTenantAsync(Guid tenantId);
        Task UpdateAsync(User user);
        Task AddAsync(User user);
        Task SaveChangesAsync();
        Task<Role> GetRoleByNameAsync(string name);
        Task AddRoleAsync(Role role);

        Task AddRefreshTokenAsync(RefreshToken token);
        Task<RefreshToken> GetRefreshTokenAsync(string token);
        Task RevokeRefreshTokenAsync(RefreshToken token);
        Task AddPasswordResetTokenAsync(PasswordResetToken token);
        Task<PasswordResetToken> GetPasswordResetTokenByHashAsync(string tokenHash);
        Task MarkPasswordResetTokenUsedAsync(PasswordResetToken token);
    }
}

