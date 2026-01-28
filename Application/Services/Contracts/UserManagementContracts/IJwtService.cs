using Application.Dtos.UserManagementDtos.AccountAppDtos;
using Application.Dtos.UserManagementDtos.UserAppDtos;

namespace Application.Services.Contracts.UserManagementContracts
{
    public interface IJwtTokenService
    {
        Task<IResponse<JwtTokenAppDto>> Authenticate(RegisterUserResultAppDto getUserAppDto);
    }
}
