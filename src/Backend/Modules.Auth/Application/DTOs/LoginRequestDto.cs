namespace Kripton.Erp.Modules.Auth.Application.DTOs
{
    public class LoginRequestDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Device { get; set; } // opcional para rastrear refresh tokens por dispositivo
    }
}

