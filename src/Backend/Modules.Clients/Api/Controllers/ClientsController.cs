using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Clients.Application.DTOs;
using Kripton.Erp.Modules.Clients.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kripton.Erp.Modules.Clients.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _service;

        public ClientsController(IClientService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateClientDto dto)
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
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateClientDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpPatch("{id:guid}/delete")]
        public async Task<IActionResult> SoftDelete(Guid id)
        {
            await _service.SoftDeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id:guid}/purchases")]
        public async Task<IActionResult> AddPurchase(Guid id, [FromBody] PurchaseDto dto)
        {
            await _service.AddPurchaseAsync(id, dto);
            return NoContent();
        }

        [HttpGet("{id:guid}/purchases")]
        public async Task<IActionResult> GetPurchases(Guid id)
        {
            var hist = await _service.GetPurchaseHistoryAsync(id);
            return Ok(hist);
        }

        [HttpGet("{id:guid}/credit")]
        public async Task<IActionResult> GetCreditSummary(Guid id)
        {
            var summary = await _service.GetCreditSummaryAsync(id);
            return Ok(summary);
        }
    }
}

