using System;
using System.Collections.Generic;

namespace Kripton.Erp.Modules.Orders.Application.DTOs
{
    public class CreateOrderDto
    {
        public Guid TenantId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid ClientId { get; set; }
        public List<CreateOrderItemDto> Items { get; set; } = new List<CreateOrderItemDto>();
    }

    public class CreateOrderItemDto
    {
        public Guid ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal Taxes { get; set; }
    }

    public class OrderDto
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public Guid ClientId { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }

    public class OrderItemDto
    {
        public Guid ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal Taxes { get; set; }
        public decimal LineTotal { get; set; }
    }
}

