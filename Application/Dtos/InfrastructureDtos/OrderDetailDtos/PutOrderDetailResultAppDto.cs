using Domain.Aggregates.ProductAggregates;
using Domain.Aggregates.UserManagementAggregates;
using Domain.Enums.InfrastructureEnums;

namespace Application.Dtos.InfrastructureDtos.OrderDetailDtos
{
    public class PutOrderDetailResultAppDto
    {
        #region [ - Id - ]
        public int Id { get; set; }
        #endregion

        #region [ - Quantity - ]
        public int Quantity { get; set; }
        #endregion

        #region [ - IsPaid - ]
        public PurchaseState IsPaid { get; set; }
        #endregion
    }
}
