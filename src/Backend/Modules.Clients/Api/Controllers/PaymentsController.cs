using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Clients.Application.DTOs;
using Kripton.Erp.Modules.Clients.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kripton.Erp.Modules.Clients.Api.Controllers
{
    [ApiController]
    [Route("api/v1/clients/{clientId:guid}/[controller]")]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IClientService _service;

        public PaymentsController(IClientService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> AddPayment(Guid clientId, [FromBody] PaymentDto dto)
        {
            await _service.AddPaymentAsync(clientId, dto);
            return NoContent();
        }
    }
}

