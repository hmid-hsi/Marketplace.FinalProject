using Application.Dtos.UserManagementDtos.UserAppDtos;

namespace Application.Services.Contracts.UserManagementContracts
{
    public interface IUserService
    {
        Task<IResponse<object>> Register(RegisterUserAppDto model);
        Task<IResponse<object>> Edit(EditUserAppDto model);
        Task<IResponse<object>> EditUserRoles(EditUserRolesAppDto model);
        Task<IResponse<object>> Delete(UserIdentificationAppDto model);
        Task<IResponse<GetUserAppDto>> Find(UserIdentificationAppDto model);
        Task<IResponse<GetUserRolesAppDto>> GetUserRoles(UserIdentificationAppDto model);
        Task<IResponse<List<GetUserAppDto>>> GetAll();
    }
}
