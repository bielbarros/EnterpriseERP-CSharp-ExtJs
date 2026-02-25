using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Auth.Application.Services;
using Kripton.Erp.Modules.Auth.Application.Services.Interfaces;
using Kripton.Erp.Modules.Auth.Domain.Entities;
using Kripton.Erp.Modules.Auth.Domain.Repositories;
using Kripton.Erp.Modules.Auth.Infra.Repositories;
using Kripton.Erp.Modules.Auth.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Auth.Tests
{
    public class FakeEmailSender : IEmailSender
    {
        public string LastToken { get; private set; }
        public Task SendPasswordResetAsync(string email, string resetToken)
        {
            LastToken = resetToken;
            return Task.CompletedTask;
        }
    }

    public class AuthServiceTests
    {
        private AuthDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<AuthDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AuthDbContext(options);
        }

        [Fact]
        public async Task ForgotAndResetPassword_Works()
        {
            var db = CreateDb();
            var user = new User { Email = "test@example.com", Name = "Test", PasswordHash = BCrypt.Net.BCrypt.HashPassword("oldpass"), TenantId = Guid.NewGuid() };
            db.Users.Add(user);
            await db.SaveChangesAsync();

            var repo = new UserRepository(db);
            var tokenService = new Kripton.Erp.Modules.Auth.Infra.Services.JwtTokenService(new Microsoft.Extensions.Configuration.ConfigurationBuilder().AddInMemoryCollection().Build(), repo);
            var emailSender = new FakeEmailSender();
            var authService = new AuthService(repo, tokenService, emailSender);

            await authService.ForgotPasswordAsync(new Application.DTOs.ForgotPasswordDto { Email = user.Email });
            Assert.False(string.IsNullOrEmpty(emailSender.LastToken));

            var resetDto = new Application.DTOs.ResetPasswordDto { Token = emailSender.LastToken, NewPassword = "newpass123" };
            await authService.ResetPasswordAsync(resetDto);

            var updated = await repo.GetByEmailAsync(user.Email);
            Assert.True(BCrypt.Net.BCrypt.Verify("newpass123", updated.PasswordHash));
        }
    }
}

