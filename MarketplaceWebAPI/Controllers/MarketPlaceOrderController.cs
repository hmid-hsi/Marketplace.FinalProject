using System.Security.Claims;
using Application.Dtos.InfrastructureDtos.OrderDtos;
using Application.Services.Contracts.InfrastructureContracts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PublicTools.Resources;
using ResponseFramework;

namespace MarketplaceWebAPI.Controllers
{
    [Route("api/Order/[action]")]
    [ApiController]
    public class MarketPlaceOrderController : ControllerBase
    {
        private readonly IOrderService _service;

        #region [- ctor -]
        public MarketPlaceOrderController(IOrderService service)
        {
            _service = service;
        }
        #endregion

        #region [- Post() -]
        [HttpPost(Name = "PostOrder")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> Post([FromBody] PostOrderAppDto model)
        {
            if (model?.OrderDetails == null || !model.OrderDetails.Any())
                return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { success = false, message = "UserId missing from token" });

            var postResult = await _service.Post(model, userId);
            return new JsonResult(postResult);
        }
        #endregion

        #region [- GetAll() -]
        [HttpGet(Name = "GetAllOrder")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { success = false, message = "UserId missing from token" });

            var result = await _service.GetAll(userId);
            return new JsonResult(result);
        }
        #endregion
    }
}
