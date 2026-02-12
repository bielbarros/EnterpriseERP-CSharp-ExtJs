using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Inventory.Application.DTOs;
using Kripton.Erp.Modules.Inventory.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kripton.Erp.Modules.Inventory.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class StockController : ControllerBase
    {
        private readonly IInventoryService _service;

        public StockController(IInventoryService service)
        {
            _service = service;
        }

        [HttpPost("movements")]
        public async Task<IActionResult> AddMovement([FromBody] CreateStockMovementDto dto)
        {
            var created = await _service.AddMovementAsync(dto);
            return CreatedAtAction(nameof(GetMovements), new { productId = created.ProductId, companyId = created.CompanyId }, created);
        }

        [HttpGet("products/{productId:guid}/company/{companyId:guid}/balance")]
        public async Task<IActionResult> GetBalance(Guid productId, Guid companyId)
        {
            var balance = await _service.GetStockLevelAsync(productId, companyId);
            return Ok(new { productId, companyId, balance });
        }

        [HttpGet("movements")]
        public async Task<IActionResult> GetMovements([FromQuery] Guid productId, [FromQuery] Guid companyId, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
        {
            var list = await _service.GetMovementsAsync(productId, companyId, from, to);
            return Ok(list);
        }
    }
}

