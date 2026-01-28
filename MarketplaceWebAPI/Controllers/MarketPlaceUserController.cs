using Application.Dtos.UserManagementDtos.UserAppDtos;
using Application.Services.Contracts.UserManagementContracts;
using Microsoft.AspNetCore.Mvc;
using PublicTools.Resources;
using ResponseFramework;

namespace MarketplaceAdministrationWebAPI.Controllers
{
    [Route("api/MarketPlaceUser/[action]")]
    [ApiController]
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
            if (string.IsNullOrEmpty(model.Password)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));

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

        #region [- EditUserRoles() -]
        [HttpPost(Name = "EditUserRoles")]
        public async Task<IActionResult> EditUserRoles(EditUserRolesAppDto editUserRolesAppDto)
        {
            var editUserRolesResult = await _service.EditUserRoles(editUserRolesAppDto);
            return new JsonResult(editUserRolesResult);
        }
        #endregion

        #region [- Delete() -]
        //[HttpDelete(Name = "DeleteUser")]
        //public async Task<IActionResult> DeleteUser(UserIdentificationAppDto getUserIdentificationAppDto) 
        //{
        //    var response = await _service.DeleteUser(getUserIdentificationAppDto);
        //    return new JsonResult(response);
        //}
        #endregion

        #region [- GetUsers() -]
        [HttpGet(Name = "Users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _service.GetAll();
            return new JsonResult(users.Result);
        }
        #endregion

        #region [- Find() -]
        [HttpGet(Name = "Find")]
        public async Task<IActionResult> Find([FromQuery] string id)
        {
            var model = new UserIdentificationAppDto() { UserId = id };
            var user = await _service.Find(model);
            return new JsonResult(user.Result);
        }
        #endregion
    }
}
