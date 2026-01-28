using Domain.Aggregates.ProductAggregates;

namespace Application.Dtos.InfrastructureDtos.OrderDtos
{
    public class PostOrderAppDto
    {
        public int Id { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; }
            = new List<OrderDetail>();
        public int ItemsCount { get; set; }
    }
}
