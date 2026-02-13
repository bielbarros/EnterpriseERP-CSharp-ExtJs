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
        [HttpGet("accounts/company/{companyId:guid}")]
        public async Task<IActionResult> ListByCompany(Guid companyId)
        {
            var list = await _arService.ListByCompanyAsync(companyId);
            return Ok(new { data = list, total = list is System.Collections.Generic.ICollection<Kripton.Erp.Modules.Finance.Application.DTOs.CreditEntryDto> c ? c.Count : (list == null ? 0 : System.Linq.Enumerable.Count(list)) });
        }

        [HttpGet("accounts/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var ar = await _arService.GetByIdAsync(id);
            if (ar == null) return NotFound();
            return Ok(ar);
        }

        [HttpPost("accounts/{id:guid}/pay")]
        public async Task<IActionResult> Pay(Guid id, [FromBody] dynamic body)
        {
            try
            {
                decimal amount = (decimal)body.amount;
                DateTime when = body.paymentDate != null ? (DateTime)body.paymentDate : DateTime.UtcNow;
                await _arService.ApplyPaymentAsync(id, amount, when);
                return NoContent();
            }
            catch (Kripton.Erp.Common.Exceptions.BusinessException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}

