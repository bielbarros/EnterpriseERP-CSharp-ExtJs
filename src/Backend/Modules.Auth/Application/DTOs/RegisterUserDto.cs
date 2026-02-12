using System;

namespace Kripton.Erp.Modules.Auth.Application.DTOs
{
    public class RegisterUserDto
    {
        public Guid TenantId { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
    }
}

