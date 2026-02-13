using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Auth.Application.DTOs;
using Kripton.Erp.Modules.Auth.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kripton.Erp.Modules.Auth.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            // Register the user and immediately return login tokens so the client
            // can auto-login without an extra request. This avoids race conditions
            // and gives a nicer UX.
            await _authService.RegisterAsync(dto);

            // Perform login to generate tokens for the newly created user.
            var loginDto = new LoginRequestDto
            {
                Email = dto.Email,
                Password = dto.Password,
                Device = "web" // client may override
            };
            var tokens = await _authService.LoginAsync(loginDto);
            return Ok(tokens);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            var tokens = await _authService.LoginAsync(dto);
            return Ok(tokens);
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto dto)
        {
            var tokens = await _authService.RefreshTokenAsync(dto);
            return Ok(tokens);
        }

        [HttpPost("forgot")]
        [AllowAnonymous]
        public async Task<IActionResult> Forgot([FromBody] ForgotPasswordDto dto)
        {
            await _authService.ForgotPasswordAsync(dto);
            return NoContent();
        }

        [HttpPost("reset")]
        [AllowAnonymous]
        public async Task<IActionResult> Reset([FromBody] ResetPasswordDto dto)
        {
            await _authService.ResetPasswordAsync(dto);
            return NoContent();
        }
    }
}

