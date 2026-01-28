using Application.Dtos.InfrastructureDtos.OrderDetailDtos;

namespace Application.Services.Contracts.InfrastructureContracts
{
    public interface IOrderDetailService
    {
        Task<IResponse<object>> Post(PostOrderDetailAppDto model, string userId);
        Task<IResponse<object>> Put(PutOrderDetailAppDto model, string userId);
        Task<IResponse<object>> Delete(DeleteOrderDetailAppDto model, string userId);
        Task<IResponse<List<GetOrderDetailAppDto>>> GetAll(string userId);
    }
}
