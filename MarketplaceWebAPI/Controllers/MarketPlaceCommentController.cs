using System.Security.Claims;
using Application.Dtos.InfrastructureDtos.CommentDtos;
using Application.Services.Contracts.InfrastructureContracts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PublicTools.Resources;
using ResponseFramework;

namespace MarketplaceWebAPI.Controllers
{
    [Route("api/MarketPlaceComment/[action]")]
    [ApiController]
    public class MarketPlaceCommentController : ControllerBase
    {
        private readonly ICommentService _service;

        #region [- ctor -]
        public MarketPlaceCommentController(ICommentService service)
        {
            _service = service;
        }
        #endregion

        #region [- Post() -]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostCommentAppDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _service.Post(model, userId);
            return new JsonResult(result);
        }
        #endregion

        #region [- Delete() -]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] DeleteCommentAppDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _service.Delete(model, userId);
            return new JsonResult(result);
        }
        #endregion

        #region [- GetAll() -]
        [HttpGet("{productId}")]
        public async Task<IActionResult> GetAll(int productId)
        {
            var result = await _service.GetAll(productId);
            return new JsonResult(result);
        }
        #endregion
    }
}
