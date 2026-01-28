using Application.Dtos.UserManagementDtos.UserAppDtos;
using Application.Services.Contracts.UserManagementContracts;
using Microsoft.AspNetCore.Mvc;
using PublicTools.Resources;
using ResponseFramework;

namespace MarketplaceShopWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]

    public class MarketPlaceUserController : ControllerBase
    {
        private readonly IUserService _service;

        #region [- ctor -]
        public MarketPlaceUserController(IUserService service)
        {
            _service = service;
        }
        #endregion

        #region [- Register() -]
        [HttpPost(Name = "Register")]
        public async Task<IActionResult> Register(RegisterUserAppDto model)
        {
            if (string.IsNullOrEmpty(model.UserName)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (string.IsNullOrEmpty(model.CellPhone)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (string.IsNullOrEmpty(model.Email)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (string.IsNullOrEmpty(model.Password)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            //if (!model.PhoneNumber.IsMobileNumber()) return new Response<int>(ServiceMessages.InvalidMobileNumber);
            //if (model.Password.Length < 8) return new Response<int>(MessageResource.InvalidPasswordLenght.Fill("8"));
            var registerResult = await _service.Register(model);
            return new JsonResult(registerResult);
        }
        #endregion

        #region [- Edit() -]
        [HttpPut(Name = "Edit")]
        public async Task<IActionResult> Edit(EditUserAppDto model)
        {
            var editResult = await _service.Edit(model);
            return new JsonResult(editResult);

        }
        #endregion

    }
}
