using Kripton.Erp.Modules.Orders.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Orders.Application.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CreateAsync(CreateOrderDto dto);
        Task<OrderDto?> GetByIdAsync(Guid id);
        Task ConfirmOrderAsync(Guid id, Guid userId);
        Task CancelOrderAsync(Guid id, Guid userId);
        Task<IEnumerable<OrderDto>> ListByCompanyAsync(Guid companyId);
        // List orders by tenant id
        Task<IEnumerable<OrderDto>> ListByTenantAsync(Guid tenantId);
    }
}

