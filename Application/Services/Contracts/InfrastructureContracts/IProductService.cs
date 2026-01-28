using Application.Dtos.InfrastructureDtos.ProductDtos;

namespace Application.Services.Contracts.InfrastructureContracts
{
    public interface IProductService
    {
        Task<IResponse<object>> Post(PostProductAppDto model);
        Task<IResponse<object>> Put(PutProductAppDto model);
        Task<IResponse<object>> Delete(DeleteProductAppDto model);
        Task<IResponse<List<GetProductAppDto>>> GetAll();
    }
}
