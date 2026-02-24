using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Kripton.Erp.Modules.Orders.Application.DTOs;
using Kripton.Erp.Modules.Orders.Application.Services.Interfaces;
using Kripton.Erp.Modules.Orders.Domain.Repositories;
using Kripton.Erp.Modules.Orders.Domain.Entities;
using Kripton.Erp.Modules.Inventory.Application.Services.Interfaces;

namespace Kripton.Erp.Modules.Orders.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repo;
        private readonly IInventoryService _inventory;
        private readonly Kripton.Erp.Modules.Finance.Application.Services.Interfaces.IAccountsReceivableService _arService;

        public OrderService(IOrderRepository repo, IInventoryService inventory, Kripton.Erp.Modules.Finance.Application.Services.Interfaces.IAccountsReceivableService arService)
        {
            _repo = repo;
            _inventory = inventory;
            _arService = arService;
        }

        public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
        {
            var order = new Order
            {
                TenantId = dto.TenantId,
                CompanyId = dto.CompanyId,
                ClientId = dto.ClientId
            };

            decimal total = 0m;
            foreach (var i in dto.Items)
            {
                var lineTotal = (i.UnitPrice * i.Quantity) - i.Discount + i.Taxes;
                var item = new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Discount = i.Discount,
                    Taxes = i.Taxes,
                    LineTotal = lineTotal
                };
                order.Items.Add(item);
                total += lineTotal;
            }
            order.TotalAmount = total;

            await _repo.AddAsync(order);
            await _repo.SaveChangesAsync();

            return Map(order);
        }

        public async Task<OrderDto?> GetByIdAsync(Guid id)
        {
            var o = await _repo.GetByIdAsync(id);
            if (o == null) return null;
            return Map(o);
        }

        public async Task ConfirmOrderAsync(Guid id, Guid userId)
        {
            var o = await _repo.GetByIdAsync(id);
            if (o == null) throw new Kripton.Erp.Common.Exceptions.BusinessException("Pedido não encontrado.");
            if (o.Status != OrderStatus.Draft) throw new Kripton.Erp.Common.Exceptions.BusinessException("Somente pedidos em rascunho podem ser confirmados.");

            // For each item, if product controls stock, create exit movement
            foreach (var item in o.Items)
            {
                // Create stock exit movement; InventoryService will check balance
                var move = new Kripton.Erp.Modules.Inventory.Application.DTOs.CreateStockMovementDto
                {
                    ProductId = item.ProductId,
                    CompanyId = o.CompanyId,
                    Type = "Exit",
                    Quantity = item.Quantity,
                    Reference = $"Order:{o.Id}",
                    UserId = userId
                };
                await _inventory.AddMovementAsync(move);
            }

            o.Status = OrderStatus.Confirmed;
            await _repo.UpdateAsync(o);
            await _repo.SaveChangesAsync();
            
            // criar conta a receber para o pedido (duplica lógica de vencimento: 30 dias)
            var arDto = new Kripton.Erp.Modules.Finance.Application.DTOs.CreateAccountsReceivableDto
            {
                OrderId = o.Id,
                CompanyId = o.CompanyId,
                ClientId = o.ClientId,
                Amount = o.TotalAmount,
                DueDate = DateTime.UtcNow.AddDays(30),
                Description = $"Conta gerada para pedido {o.Id}"
            };
            await _arService.CreateForOrderAsync(arDto);
        }

        public async Task CancelOrderAsync(Guid id, Guid userId)
        {
            var o = await _repo.GetByIdAsync(id);
            if (o == null) throw new Kripton.Erp.Common.Exceptions.BusinessException("Pedido não encontrado.");
            if (o.Status == OrderStatus.Cancelled) return;

            // If already confirmed, create compensating stock entries (reverse)
            if (o.Status == OrderStatus.Confirmed)
            {
                foreach (var item in o.Items)
                {
                    var move = new Kripton.Erp.Modules.Inventory.Application.DTOs.CreateStockMovementDto
                    {
                        ProductId = item.ProductId,
                        CompanyId = o.CompanyId,
                        Type = "Entry",
                        Quantity = item.Quantity,
                        Reference = $"OrderCancel:{o.Id}",
                        UserId = userId
                    };
                    await _inventory.AddMovementAsync(move);
                }
            }

            o.Status = OrderStatus.Cancelled;
            await _repo.UpdateAsync(o);
            await _repo.SaveChangesAsync();
        }

        public async Task<IEnumerable<OrderDto>> ListByCompanyAsync(Guid companyId)
        {
            var list = await _repo.ListByCompanyAsync(companyId);
            return list.Select(Map);
        }

        public async Task<IEnumerable<OrderDto>> ListByTenantAsync(Guid tenantId)
        {
            var list = await _repo.ListByTenantAsync(tenantId);
            return list.Select(Map);
        }

        private OrderDto Map(Order o) => new OrderDto
        {
            Id = o.Id,
            CompanyId = o.CompanyId,
            ClientId = o.ClientId,
            Status = o.Status.ToString(),
            TotalAmount = o.TotalAmount,
            Items = o.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Discount = i.Discount,
                Taxes = i.Taxes,
                LineTotal = i.LineTotal
            }).ToList()
        };
    }
}

