using System;
using System.Linq;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Auth.Application.DTOs;
using Kripton.Erp.Modules.Auth.Domain.Repositories;
using Kripton.Erp.Modules.Auth.Infra.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Kripton.Erp.Modules.Auth.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly AuthDbContext _db;

        public UsersController(IUserRepository userRepo, AuthDbContext db)
        {
            _userRepo = userRepo;
            _db = db;
        }

        [HttpGet("tenant/{tenantId:guid}")]
        public async Task<IActionResult> ListByTenant(Guid tenantId)
        {
            var users = await _userRepo.ListByTenantAsync(tenantId);
            var dtos = users.Select(u => new UserDto {
                Id = u.Id,
                TenantId = u.TenantId,
                Email = u.Email,
                Name = u.Name,
                IsActive = u.IsActive,
                Roles = u.Roles?.Select(r => r.Name).ToList() ?? new List<string>()
            });
            return Ok(new { data = dtos, total = dtos.Count() });
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var u = await _userRepo.GetByIdAsync(id);
            if (u == null) return NotFound();
            var dto = new UserDto {
                Id = u.Id,
                TenantId = u.TenantId,
                Email = u.Email,
                Name = u.Name,
                IsActive = u.IsActive,
                Roles = u.Roles?.Select(r => r.Name).ToList() ?? new List<string>()
            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            // reuse AuthService registration logic would be ideal; implement minimal here
            var existing = await _userRepo.GetByEmailAsync(dto.Email);
            if (existing != null) return Conflict("Email já cadastrado.");

            var user = new Kripton.Erp.Modules.Auth.Domain.Entities.User {
                TenantId = dto.TenantId,
                Email = dto.Email.ToLowerInvariant(),
                Name = dto.Name,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor:12),
                IsActive = true
            };
            // attach roles
            foreach(var roleName in dto.Roles.Distinct()){
                var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
                if (role != null) user.Roles.Add(role);
            }

            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();

            var created = new UserDto {
                Id = user.Id,
                TenantId = user.TenantId,
                Email = user.Email,
                Name = user.Name,
                IsActive = user.IsActive,
                Roles = user.Roles.Select(r => r.Name).ToList()
            };
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserDto dto)
        {
            var u = await _userRepo.GetByIdAsync(id);
            if (u == null) return NotFound();
            u.Name = dto.Name;
            u.IsActive = dto.IsActive;
            if (!string.IsNullOrWhiteSpace(dto.NewPassword)){
                u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword, workFactor:12);
            }
            // update roles: replace
            u.Roles.Clear();
            foreach(var roleName in dto.Roles.Distinct()){
                var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
                if (role != null) u.Roles.Add(role);
            }
            await _userRepo.UpdateAsync(u);
            await _userRepo.SaveChangesAsync();
            return NoContent();
        }
    }
}

