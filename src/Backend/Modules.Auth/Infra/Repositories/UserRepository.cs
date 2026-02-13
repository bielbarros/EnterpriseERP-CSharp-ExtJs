using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Auth.Domain.Entities;
using Kripton.Erp.Modules.Auth.Domain.Repositories;
using Kripton.Erp.Modules.Auth.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Auth.Infra.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AuthDbContext _db;

        public UserRepository(AuthDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(User user)
        {
            await _db.Users.AddAsync(user);
        }
        
        public async Task<Role> GetRoleByNameAsync(string name)
        {
            return await _db.Roles.FirstOrDefaultAsync(r => r.Name == name);
        }

        public async Task AddRoleAsync(Role role)
        {
            await _db.Roles.AddAsync(role);
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _db.Users
                .Include(u => u.Roles)
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<User> GetByIdAsync(Guid id)
        {
            return await _db.Users
                .Include(u => u.Roles)
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<IEnumerable<User>> ListByTenantAsync(Guid tenantId)
        {
            return await _db.Users
                .Include(u => u.Roles)
                .Where(u => u.TenantId == tenantId)
                .ToListAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _db.Users.Update(user);
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }

        public async Task AddRefreshTokenAsync(RefreshToken token)
        {
            await _db.RefreshTokens.AddAsync(token);
        }

        public async Task<RefreshToken> GetRefreshTokenAsync(string token)
        {
            return await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == token);
        }

        public async Task RevokeRefreshTokenAsync(RefreshToken token)
        {
            _db.RefreshTokens.Update(token);
        }

        public async Task AddPasswordResetTokenAsync(PasswordResetToken token)
        {
            await _db.PasswordResetTokens.AddAsync(token);
        }

        public async Task<PasswordResetToken> GetPasswordResetTokenByHashAsync(string tokenHash)
        {
            return await _db.PasswordResetTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash);
        }

        public async Task MarkPasswordResetTokenUsedAsync(PasswordResetToken token)
        {
            _db.PasswordResetTokens.Update(token);
        }
    }
}

