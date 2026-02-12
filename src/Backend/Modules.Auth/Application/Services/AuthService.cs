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
                TenantId = dto.TenantId,
                Email = dto.Email.ToLowerInvariant(),
                Name = dto.Name,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: BcryptWorkFactor),
                IsActive = true
            };

            // default role
            user.Roles.Add(new Role { Name = "Usuário" });

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();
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

            // gerar token temporário para reset (pode ser JWT ou GUID salvo em tabela)
            var resetToken = Guid.NewGuid().ToString("N");

            // TODO: persistir reset token com expiração e enviar por e-mail
            await _emailSender.SendPasswordResetAsync(user.Email, resetToken);
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            // TODO: validar token (buscar tabela de tokens) e obter usuário
            throw new NotImplementedException("Implementar lógica de reset usando tokens persistidos.");
        }
    }

    // Email sender interface (cross-cutting). Implementação na Infra.
    public interface IEmailSender
    {
        Task SendPasswordResetAsync(string email, string resetToken);
    }
}

