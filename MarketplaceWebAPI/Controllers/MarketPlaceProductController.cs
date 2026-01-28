using Application.Dtos.InfrastructureDtos.ProductDtos;
using Application.Services.Contracts.InfrastructureContracts;
using Microsoft.AspNetCore.Mvc;
using PublicTools.Resources;
using ResponseFramework;

namespace MarketplaceWebAPI.Controllers
{
    [Route("api/MarketPlaceProduct/[action]")]
    [ApiController]
    public class MarketPlaceProductController : ControllerBase
    {
        private readonly IProductService _service;

        #region [- ctor -]
        public MarketPlaceProductController(IProductService service)
        {
            _service = service;
        }
        #endregion

        #region [- Post() -]
        [HttpPost(Name = "PostProduct")]
        public async Task<IActionResult> Post([FromBody] PostProductAppDto model)
        {
            if (string.IsNullOrEmpty(model.Title)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (model.CategoryTitle.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (model.Description.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (model.Quantity.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (model.UnitPrice.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (model.Rate.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (model.Comments.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            var postResult = await _service.Post(model);
            return new JsonResult(postResult);
        }
        #endregion

        #region [- Put() -]
        [HttpPut(Name = "PutProduct")]
        public async Task<IActionResult> Put(PutProductAppDto model)
        {
            if (string.IsNullOrEmpty(model.Title)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (model.CategoryTitle.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (model.Description.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (model.Quantity.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (model.UnitPrice.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (model.Rate.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            if (model.Comments.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            var putResult = await _service.Put(model);
            return new JsonResult(putResult);
        }
        #endregion

        #region [- Delete() -]
        [HttpDelete(Name = "DeleteProduct")]
        public async Task<IActionResult> Delete(DeleteProductAppDto model)
        {
            if (model.Id.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
            var deleteResponse = await _service.Delete(model);
            return new JsonResult(deleteResponse);
        }
        #endregion

        #region [- GetAll() -]
        [HttpGet(Name = "GetAllProduct")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAll();
            return new JsonResult(result);
        }
        #endregion
    }
}
