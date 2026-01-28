using Application.Dtos.FindingDtos.FindingTypeAppDtos;
using Application.Services.Contracts.FindingContracts;
using Microsoft.AspNetCore.Mvc;
using PublicTools.Resources;
using ResponseFramework;

namespace MarketplaceAdministrationWebAPI.Controllers
{
    [Route("api/MarketPlaceFindingType/[action]")]
    [ApiController]
    public class MarketPlaceFindingTypeController : ControllerBase
    {
        private readonly IFindingTypeService _service;

        #region [- ctor -]
        public MarketPlaceFindingTypeController(IFindingTypeService service)
        {
            _service = service;
        }
        #endregion

        #region [- Post() -]
        [HttpPost(Name = "PostFindingType")]
        public async Task<IActionResult> Post(PostFindingTypeAppDto model)
        {
            if (string.IsNullOrEmpty(model.Title)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            var result = await _service.Post(model);
            return new JsonResult(result);
        }
        #endregion

        #region [- Put() -]
        [HttpPut(Name = "PutFindingType")]
        public async Task<IActionResult> Put(PutFindingTypeAppDto model)
        {
            if (string.IsNullOrEmpty(model.Title)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            var result = await _service.Put(model);
            return new JsonResult(result);
        }
        #endregion

        #region [- Delete() -]
        [HttpDelete(Name = "DeleteFindingType")]
        public async Task<IActionResult> Delete(DeleteFindingTypeAppDto model)
        {
            if (model.Id.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            var deleteResponse = await _service.Delete(model);
            return new JsonResult(deleteResponse);
        }
        #endregion

        #region [- GetAll() -]
        [HttpGet(Name = "GetAllFindingType")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAll();
            return new JsonResult(result);
        }
        #endregion
    }
}
