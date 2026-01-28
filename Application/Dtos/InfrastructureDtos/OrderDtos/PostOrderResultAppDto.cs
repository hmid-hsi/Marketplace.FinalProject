using Application.Dtos.InfrastructureDtos.OrderDetailDtos;
using Domain.Aggregates.ProductAggregates;

namespace Application.Dtos.InfrastructureDtos.OrderDtos
{
    public class PostOrderResultAppDto
    {
        public List<PostOrderDetailAppDto> OrderDetails { get; set; }
    }
}
