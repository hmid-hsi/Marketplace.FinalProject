using System;
using System.Collections.Generic;
using System.Text;
using Domain.Aggregates.ProductAggregates;
using Domain.Aggregates.UserManagementAggregates;
using Domain.Enums.InfrastructureEnums;

namespace Application.Dtos.InfrastructureDtos.OrderDetailDtos
{
    public class PostOrderDetailResultAppDto
    {
        #region [ - Id - ]
        public int ProductId { get; set; }
        #endregion

        //#region [ - Product - ]
        //public Product Product { get; set; }
        //#endregion

        #region [ - Quantity - ]
        public int Quantity { get; set; }
        #endregion

        //#region [ - UnitPrice - ]
        //public decimal UnitPrice { get; set; }
        //#endregion

        #region [ - Discount - ]
        public decimal Discount { get; set; }
        #endregion

    }
}
