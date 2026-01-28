using Application.Dtos.UserManagementDtos.AccountAppDtos;
using Application.Dtos.UserManagementDtos.UserAppDtos;
using Application.Services.Contracts.UserManagementContracts;
using Microsoft.AspNetCore.Mvc;

namespace MarketplaceShopWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]

    public class MarketPlaceAccountController : ControllerBase
    {
        private readonly IAccountService _service;
        private readonly IUserService _userService;

        #region [- ctor -]
        public MarketPlaceAccountController(IAccountService accountService, IUserService service)
        {
            _service = accountService;
            _userService = service;
        }
        #endregion

        #region [- SignUp() -]
        [HttpPost(Name = "SignUp")]
        public async Task<IActionResult> SignUp([FromBody] RegisterUserAppDto model)
            => new JsonResult(await _userService.Register(model));
        #endregion

        #region [- SignIn() -]
        [HttpPost(Name = "SignIn")]
        public async Task<IActionResult> SignIn([FromBody] SignInAppDto model)
            => new JsonResult(await _service.SignIn(model));
        #endregion

        #region [- SignOut() -]
        [HttpPost(Name = "SignOut")]
        public new async Task<IActionResult> SignOut() => new JsonResult(await _service.SignOut(HttpContext));
        #endregion

    }
}
