using Kripton.Erp.Modules.Auth.Application.DTOs;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Auth.Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterUserDto dto);
        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
        Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto);
        Task ForgotPasswordAsync(ForgotPasswordDto dto);
        Task ResetPasswordAsync(ResetPasswordDto dto);
    }
}

