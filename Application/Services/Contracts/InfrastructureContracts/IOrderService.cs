using Application.Dtos.InfrastructureDtos.OrderDtos;

namespace Application.Services.Contracts.InfrastructureContracts
{
    public interface IOrderService
    {
        Task<IResponse<object>> Post(PostOrderAppDto model, string userId);
        Task<IResponse<List<GetOrderAppDto>>> GetAll(string userId);
    }
}
