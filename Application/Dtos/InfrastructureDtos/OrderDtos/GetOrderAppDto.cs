using Domain.Aggregates.ProductAggregates;

namespace Application.Dtos.InfrastructureDtos.OrderDtos
{
    public class GetOrderAppDto
    {
        public int Id { get; set; }
        public int ItemsCount { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
