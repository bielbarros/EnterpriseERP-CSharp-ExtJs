using Kripton.Erp.Modules.Clients.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Clients.Application.Services.Interfaces
{
    public interface IClientService
    {
        Task<ClientDto> CreateAsync(CreateClientDto dto);
        Task<ClientDto> GetByIdAsync(Guid id);
        Task<IEnumerable<ClientDto>> ListByTenantAsync(Guid tenantId);
        Task UpdateAsync(Guid id, CreateClientDto dto);
        Task SoftDeleteAsync(Guid id);
        Task AddPurchaseAsync(Guid clientId, PurchaseDto dto);
        Task<IEnumerable<PurchaseDto>> GetPurchaseHistoryAsync(Guid clientId);
        Task AddPaymentAsync(Guid clientId, PaymentDto dto);
        Task<IEnumerable<PaymentDto>> GetPaymentsAsync(Guid clientId);
        Task<CreditSummaryDto> GetCreditSummaryAsync(Guid clientId);
    }
}

