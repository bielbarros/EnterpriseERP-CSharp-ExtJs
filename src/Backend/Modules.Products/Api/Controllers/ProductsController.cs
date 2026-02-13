using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Kripton.Erp.Modules.Products.Application.DTOs;
using Kripton.Erp.Modules.Products.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kripton.Erp.Modules.Products.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var p = await _service.GetByIdAsync(id);
            if (p == null) return NotFound();
            return Ok(p);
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

            if (!allowed.Contains(ext))
                return BadRequest("Tipo de arquivo inválido. Apenas PNG/JPG permitidos.");

            if (file.Length > 2 * 1024 * 1024) // 2MB
                return BadRequest("Arquivo muito grande. Máx 2MB.");

            if (!(file.ContentType == "image/png" || file.ContentType == "image/jpeg"))
                return BadRequest("Tipo de conteúdo inválido.");

            var fileName = $"{id}{ext}";
            var fullPath = Path.Combine(uploadsPath, fileName);

            using (var stream = System.IO.File.Create(fullPath))
            {
                await file.CopyToAsync(stream);
            }

            // update product logo URL
            var p = await _service.GetByIdAsync(id);
            if (p == null) return NotFound();
            p.LogoUrl = $"/uploads/{fileName}";

            // Persist logo URL via update
            var updateDto = new UpdateProductDto
            {
                TenantId = p.TenantId,
                SKU = p.SKU,
                Barcode = p.Barcode,
                Name = p.Name,
                Description = p.Description,
                CategoryId = p.CategoryId,
                BrandId = p.BrandId,
                UnitOfMeasure = p.UnitOfMeasure,
                Cost = p.Cost,
                Price = p.Price,
                MarginPercent = p.MarginPercent,
                MinStock = p.MinStock,
                ControlsStock = p.ControlsStock,
                LogoUrl = p.LogoUrl
            };
            await _service.UpdateAsync(id, updateDto);

            return Ok(new { logoUrl = p.LogoUrl });
        }

        [HttpGet("tenant/{tenantId:guid}")]
        public async Task<IActionResult> ListByTenant(Guid tenantId)
        {
            var list = await _service.ListByTenantAsync(tenantId);
            var dtos = list as System.Collections.Generic.IEnumerable<object> ?? list;
            var arr = dtos.ToList();
            return Ok(new { data = arr, total = arr.Count });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpPost("{id:guid}/change-price")]
        public async Task<IActionResult> ChangePrice(Guid id, [FromBody] ChangePriceDto dto)
        {
            await _service.ChangePriceAsync(id, dto);
            return NoContent();
        }

        [HttpGet("{id:guid}/price-history")]
        public async Task<IActionResult> PriceHistory(Guid id)
        {
            var hist = await _service.GetPriceHistoryAsync(id);
            return Ok(hist);
        }
    }
}

