using System.Threading.Tasks;
using Application.Dtos.UserManagementDtos.AccountAppDtos;
using Application.Services.Contracts.UserManagementContracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketplaceWebAPI.Controllers
{
    [ApiController]
    [Route("api/MarketPlaceAccount")]
    public class MarketPlaceAccountController : ControllerBase
    {
        private readonly IAccountService _service;

        public MarketPlaceAccountController(IAccountService service)
        {
            _service = service;
        }

        [HttpPost(nameof(Login))]
        public async Task<IActionResult> Login([FromBody] SignInAppDto model)
        {
            var signInResult = await _service.SignIn(model);

            if (!signInResult.IsSuccessful || signInResult.Result == null)
            {
                return StatusCode(
                    (int)signInResult.HttpStatusCode,
                    new
                    {
                        success = false,
                        message = signInResult.Message
                    });
            }

            return Ok(new
            {
                success = true,
                message = signInResult.Message,
                data = signInResult.Result
            });
        }

        [HttpPost(nameof(Logout))]
        [Authorize(AuthenticationSchemes = "Bearer")]
        public async Task<IActionResult> Logout()
        {
            var result = await _service.SignOut(HttpContext);

            return StatusCode((int)result.HttpStatusCode, new
            {
                success = result.IsSuccessful,
                message = result.Message
            });
        }
    }
}
