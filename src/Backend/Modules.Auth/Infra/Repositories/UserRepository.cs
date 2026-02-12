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
    }
}

