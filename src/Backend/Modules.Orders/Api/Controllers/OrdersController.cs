using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Orders.Application.DTOs;
using Kripton.Erp.Modules.Orders.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kripton.Erp.Modules.Orders.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        [HttpGet("tenant/{tenantId:guid}")]
        public async Task<IActionResult> ListByTenant(Guid tenantId)
        {
            var list = await _service.ListByTenantAsync(tenantId);
            var arr = list?.ToList() ?? new List<OrderDto>();
            return Ok(new { data = arr, total = arr.Count });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var o = await _service.GetByIdAsync(id);
            if (o == null) return NotFound();
            return Ok(o);
        }

        [HttpPost("{id:guid}/confirm")]
        public async Task<IActionResult> Confirm(Guid id)
        {
            var userId = Guid.Empty;
            if (User.Identity?.IsAuthenticated == true)
            {
                var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (claim != null) Guid.TryParse(claim.Value, out userId);
            }
            await _service.ConfirmOrderAsync(id, userId);
            return NoContent();
        }

        [HttpPost("{id:guid}/cancel")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            var userId = Guid.Empty;
            if (User.Identity?.IsAuthenticated == true)
            {
                var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (claim != null) Guid.TryParse(claim.Value, out userId);
            }
            await _service.CancelOrderAsync(id, userId);
            return NoContent();
        }
    }
}

