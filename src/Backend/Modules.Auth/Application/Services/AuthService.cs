using System;
using System.Linq;
using System.Threading.Tasks;
using BCrypt.Net;
using Kripton.Erp.Modules.Auth.Application.DTOs;
using Kripton.Erp.Modules.Auth.Application.Services.Interfaces;
using Kripton.Erp.Modules.Auth.Domain.Entities;
using Kripton.Erp.Modules.Auth.Domain.Repositories;

namespace Kripton.Erp.Modules.Auth.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IEmailSender _emailSender;

        // bcrypt work factor (cost) should be configurable; default 12
        private const int BcryptWorkFactor = 12;

        public AuthService(IUserRepository userRepository, ITokenService tokenService, IEmailSender emailSender)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _emailSender = emailSender;
        }

        public async Task RegisterAsync(RegisterUserDto dto)
        {
            var existing = await _userRepository.GetByEmailAsync(dto.Email);
            if (existing != null)
                throw new InvalidOperationException("Email já cadastrado.");

            var user = new User
            {
                TenantId = dto.TenantId == Guid.Empty ? Guid.NewGuid() : dto.TenantId,
                Email = dto.Email.ToLowerInvariant(),
                Name = dto.Name,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: BcryptWorkFactor),
                IsActive = true
            };

            // default role: try to reuse seeded role if exists
            var role = await _userRepository.GetRoleByNameAsync("Usuário");
            if (role == null)
            {
                role = new Role { Name = "Usuário" };
                await _userRepository.AddRoleAsync(role);
            }

            user.Roles.Add(role);

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();
            // Optionally send welcome email / audit here
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null) throw new InvalidOperationException("Credenciais inválidas.");
            if (!user.IsActive) throw new InvalidOperationException("Usuário inativo.");

            var verified = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!verified) throw new InvalidOperationException("Credenciais inválidas.");

            var (accessToken, expiresAt) = await _tokenService.GenerateAccessTokenAsync(user);
            var refreshToken = await _tokenService.GenerateRefreshTokenAsync(user, dto.Device);

            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAt = expiresAt
            };
        }

        public async Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
        {
            var ok = await _tokenService.ValidateRefreshTokenAsync(dto.RefreshToken);
            if (!ok) throw new InvalidOperationException("Refresh token inválido ou expirado.");

            var stored = await _userRepository.GetRefreshTokenAsync(dto.RefreshToken);
            if (stored == null) throw new InvalidOperationException("Refresh token inválido.");

            var user = await _userRepository.GetByIdAsync(stored.UserId);
            if (user == null) throw new InvalidOperationException("Usuário não encontrado.");

            var (accessToken, expiresAt) = await _tokenService.GenerateAccessTokenAsync(user);
            var refreshToken = await _tokenService.GenerateRefreshTokenAsync(user);

            // revoke previous refresh token
            await _tokenService.RevokeRefreshTokenAsync(dto.RefreshToken);

            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAt = expiresAt
            };
        }

        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null) return; // não vazar informação

            // gerar token criptograficamente forte (base64url)
            var rawTokenBytes = new byte[32];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(rawTokenBytes);
            }
            var resetToken = Convert.ToBase64String(rawTokenBytes).Replace('+','-').Replace('/','_').TrimEnd('=');

            // armazenar hash do token no banco (SHA256) para não salvar o token em texto
            using var sha = System.Security.Cryptography.SHA256.Create();
            var hashBytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(resetToken));
            var tokenHash = BitConverter.ToString(hashBytes).Replace("-","").ToLowerInvariant();

            var prt = new PasswordResetToken
            {
                TokenHash = tokenHash,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };

            await _userRepository.AddPasswordResetTokenAsync(prt);
            await _userRepository.SaveChangesAsync();

            await _emailSender.SendPasswordResetAsync(user.Email, resetToken);
        }
        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Token)) throw new ArgumentException("Token inválido.");
            if (string.IsNullOrWhiteSpace(dto.NewPassword)) throw new ArgumentException("Nova senha inválida.");

            using var sha = System.Security.Cryptography.SHA256.Create();
            var hashBytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(dto.Token));
            var tokenHash = BitConverter.ToString(hashBytes).Replace("-","").ToLowerInvariant();

            var stored = await _userRepository.GetPasswordResetTokenByHashAsync(tokenHash);
            if (stored == null) throw new InvalidOperationException("Token inválido ou expirado.");
            if (stored.UsedAt != null) throw new InvalidOperationException("Token já utilizado.");
            if (stored.ExpiresAt < DateTime.UtcNow) throw new InvalidOperationException("Token expirado.");

            var user = await _userRepository.GetByIdAsync(stored.UserId);
            if (user == null) throw new InvalidOperationException("Usuário não encontrado.");

            // atualizar senha
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword, workFactor: BcryptWorkFactor);
            stored.UsedAt = DateTime.UtcNow;

            await _userRepository.MarkPasswordResetTokenUsedAsync(stored);
            await _userRepository.SaveChangesAsync();
        }
    }

    // Email sender interface (cross-cutting). Implementação na Infra.
    public interface IEmailSender
    {
        Task SendPasswordResetAsync(string email, string resetToken);
    }
}

