using System;
using System.Threading.Tasks;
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

        [HttpGet("tenant/{tenantId:guid}")]
        public async Task<IActionResult> ListByTenant(Guid tenantId)
        {
            var list = await _service.ListByTenantAsync(tenantId);
            return Ok(list);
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

