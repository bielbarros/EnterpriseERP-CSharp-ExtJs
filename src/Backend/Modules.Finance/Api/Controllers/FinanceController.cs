using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Finance.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kripton.Erp.Modules.Finance.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class FinanceController : ControllerBase
    {
        private readonly IAccountsReceivableService _arService;

        public FinanceController(IAccountsReceivableService arService)
        {
            _arService = arService;
        }

        [HttpGet("accounts/order/{orderId:guid}")]
        public async Task<IActionResult> GetByOrder(Guid orderId)
        {
            var ar = await _arService.GetByOrderAsync(orderId);
            if (ar == null) return NotFound();
            return Ok(ar);
        }
    }
}

