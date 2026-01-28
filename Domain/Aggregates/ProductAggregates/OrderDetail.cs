using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Domain.Aggregates.UserManagementAggregates;
using Domain.Enums.InfrastructureEnums;
using Domain.Frameworks.Abstracts;

namespace Domain.Aggregates.ProductAggregates
{
    public class OrderDetail : IDbSetEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string UserId { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public User User { get; set; }
        public int Quantity { get; set; }
        public decimal Discount { get; set; }
        public PurchaseState IsPaid { get; set; }
    }
}
