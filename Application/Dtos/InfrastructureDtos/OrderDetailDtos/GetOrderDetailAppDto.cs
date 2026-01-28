using System;
using System.Collections.Generic;
using System.Text;
using Domain.Aggregates.ProductAggregates;
using Domain.Aggregates.UserManagementAggregates;
using Domain.Enums.InfrastructureEnums;

namespace Application.Dtos.InfrastructureDtos.OrderDetailDtos
{
    public class GetOrderDetailAppDto
    {
        public int Id { get; set; }      
        public int ProductId { get; set; }     
        public string UserId { get; set; }      
        public int OrderId { get; set; }      
        public string UserName { get; set; }   
        public int Quantity { get; set; }      
        public decimal Discount { get; set; }   
        public PurchaseState IsPaid { get; set; } 
        public string ProductTitle { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
    }
}
