using System.Security.Claims;
using Application.Dtos.InfrastructureDtos.OrderDetailDtos;
using Application.Services.Contracts.InfrastructureContracts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PublicTools.Resources;
using ResponseFramework;

namespace MarketplaceWebAPI.Controllers
{
    [Route("api/MarketPlaceOrderDetail/[action]")]
    [ApiController]
    public class MarketPlaceOrderDetailController : ControllerBase
    {
        private readonly IOrderDetailService _service;

        public MarketPlaceOrderDetailController(IOrderDetailService service)
        {
            _service = service;
        }

        #region [- Post() -]
        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> Post([FromBody] PostOrderDetailAppDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("UserId missing from token");

            var result = await _service.Post(model, userId);
            return new JsonResult(result);
        }
        #endregion

        [HttpPut]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> Put([FromBody] PutOrderDetailAppDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("UserId missing from token");

            var result = await _service.Put(model, userId);
            return new JsonResult(result);
        }

        [HttpDelete]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> Delete([FromBody] DeleteOrderDetailAppDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("UserId missing from token");

            var result = await _service.Delete(model, userId);
            return new JsonResult(result);
        }

        #region [- GetAll() -]
        [HttpGet(Name = "GetAllOrderDetail")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("UserId missing from token");

            var result = await _service.GetAll(userId);
            return new JsonResult(result);
        }
        #endregion
    }
}
