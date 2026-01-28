using Application.Dtos.UserManagementDtos.AccountAppDtos;
using Microsoft.AspNetCore.Http;

namespace Application.Services.Contracts.UserManagementContracts
{
    public interface IAccountService
    {
        Task<IResponse<SignInResultAppDto>> SignIn(SignInAppDto model);
        Task<IResponse<object>> SignOut(HttpContext httpContext);
    }
}
