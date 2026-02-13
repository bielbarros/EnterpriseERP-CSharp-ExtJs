using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Companies.Application.DTOs;
using Kripton.Erp.Modules.Companies.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kripton.Erp.Modules.Companies.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService _service;

        public CompaniesController(ICompanyService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCompanyDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var c = await _service.GetByIdAsync(id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        [HttpGet("tenant/{tenantId:guid}")]
        public async Task<IActionResult> ListByTenant(Guid tenantId)
        {
            var list = await _service.ListByTenantAsync(tenantId);
            var arr = list as System.Collections.Generic.IEnumerable<object> ?? list;
            var listArr = arr.ToList();
            return Ok(new { data = listArr, total = listArr.Count });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateCompanyDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> SetStatus(Guid id, [FromQuery] bool active)
        {
            await _service.SetStatusAsync(id, active);
            return NoContent();
        }

        [HttpPost("{id:guid}/upload-logo")]
        public async Task<IActionResult> UploadLogo(Guid id)
        {
            if (!Request.HasFormContentType) return BadRequest("Content-Type inválido.");
            var form = await Request.ReadFormAsync();
            var file = form.Files.Count > 0 ? form.Files[0] : null;
            if (file == null) return BadRequest("Arquivo não enviado.");

            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsPath)) Directory.CreateDirectory(uploadsPath);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var allowed = new[] { ".png", ".jpg", ".jpeg" };
            if (!allowed.Contains(ext)) return BadRequest("Tipo de arquivo inválido. Apenas PNG/JPG permitidos.");
            if (file.Length > 2 * 1024 * 1024) return BadRequest("Arquivo muito grande. Máx 2MB.");
            if (!(file.ContentType == "image/png" || file.ContentType == "image/jpeg")) return BadRequest("Tipo de conteúdo inválido.");

            var fileName = $"{id}{ext}";
            var fullPath = Path.Combine(uploadsPath, fileName);
            using (var stream = System.IO.File.Create(fullPath))
            {
                await file.CopyToAsync(stream);
            }

            var c = await _service.GetByIdAsync(id);
            if (c == null) return NotFound();
            c.LogoUrl = $"/uploads/{fileName}";
            await _service.UpdateAsync(id, new CreateCompanyDto {
                TenantId = c.TenantId,
                Name = c.Name,
                Cnpj = c.Cnpj,
                LogoUrl = c.LogoUrl,
                Street = c.Street,
                Number = c.Number,
                Complement = c.Complement,
                Neighborhood = c.Neighborhood,
                City = c.City,
                State = c.State,
                PostalCode = c.PostalCode
            });

            return Ok(new { logoUrl = c.LogoUrl });
        }
    }
}

