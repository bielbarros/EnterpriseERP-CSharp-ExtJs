using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Kripton.Erp.Modules.Orders.Domain.Repositories;
using Kripton.Erp.Modules.Products.Domain.Repositories;
using Kripton.Erp.Modules.Finance.Application.Services.Interfaces;
using Kripton.Erp.Modules.Orders.Domain.Entities;
using Kripton.Erp.Modules.Finance.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kripton.Erp.Modules.Finance.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IProductRepository _productRepo;
        private readonly IAccountsReceivableService _arService;

        public ReportsController(IOrderRepository orderRepo, IProductRepository productRepo, IAccountsReceivableService arService)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
            _arService = arService;
        }

        // GET api/v1/reports/sales?from=2026-01-01&to=2026-01-31&companyId={guid}
        [HttpGet("sales")]
        public async Task<IActionResult> Sales([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] Guid? companyId)
        {
            if (!companyId.HasValue) return BadRequest(new { message = "companyId is required" });

            var orders = await _orderRepo.ListByCompanyAsync(companyId.Value);
            var q = orders.AsEnumerable();
            if (from.HasValue) q = q.Where(o => o.CreatedAt >= from.Value);
            if (to.HasValue) q = q.Where(o => o.CreatedAt <= to.Value);

            var series = q
                .GroupBy(o => o.CreatedAt.Date)
                .OrderBy(g => g.Key)
                .Select(g => new { date = g.Key.ToString("yyyy-MM-dd"), total = g.Sum(x => x.TotalAmount) })
                .ToList();

            return Ok(new { data = series, total = series.Count });
        }

        // GET api/v1/reports/top-products?top=10&companyId={guid}
        [HttpGet("top-products")]
        public async Task<IActionResult> TopProducts([FromQuery] int top = 10, [FromQuery] Guid? companyId = null)
        {
            if (!companyId.HasValue) return BadRequest(new { message = "companyId is required" });

            var orders = await _orderRepo.ListByCompanyAsync(companyId.Value);
            var items = orders.SelectMany(o => o.Items ?? new List<OrderItem>());
            var grouped = items
                .GroupBy(i => i.ProductId)
                .Select(g => new { productId = g.Key, quantity = g.Sum(x => x.Quantity), revenue = g.Sum(x => x.LineTotal) })
                .OrderByDescending(x => x.revenue)
                .Take(top)
                .ToList();

            // enrich with product name where possible
            var result = new List<object>();
            foreach (var it in grouped)
            {
                string name = null;
                try
                {
                    var p = await _productRepo.GetByIdAsync(it.productId);
                    if (p != null) name = p.Name;
                }
                catch { }
                result.Add(new { productId = it.productId, name = name ?? "", quantity = it.quantity, revenue = it.revenue });
            }

            return Ok(new { data = result, total = result.Count });
        }

        // GET api/v1/reports/accounts-summary?companyId={guid}
        [HttpGet("accounts-summary")]
        public async Task<IActionResult> AccountsSummary([FromQuery] Guid? companyId)
        {
            if (!companyId.HasValue) return BadRequest(new { message = "companyId is required" });

            var list = await _arService.ListByCompanyAsync(companyId.Value);
            var arr = list?.ToList() ?? new List<CreditEntryDto>();
            var totalOriginal = arr.Sum(x => x.Amount);
            var totalRemaining = arr.Sum(x => x.RemainingAmount);
            return Ok(new { data = arr, totals = new { totalOriginal, totalRemaining }, total = arr.Count });
        }
    }
}

