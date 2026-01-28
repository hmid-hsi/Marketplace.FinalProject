using Application.Dtos.FindingDtos.FindingTypeAppDtos;

namespace Application.Services.Contracts.FindingContracts
{
    public interface IFindingTypeService
    {
        Task<IResponse<object>> Post(PostFindingTypeAppDto model);
        Task<IResponse<object>> Put(PutFindingTypeAppDto model);
        Task<IResponse<object>> Delete(DeleteFindingTypeAppDto model);
        Task<IResponse<List<GetFindingTypeAppDto>>> GetAll();
    }
}
