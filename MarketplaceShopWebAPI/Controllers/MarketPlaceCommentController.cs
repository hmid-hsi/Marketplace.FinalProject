using Application.Dtos.InfrastructureDtos.CommentDtos;
using Application.Services.Contracts.InfrastructureContracts;
using Microsoft.AspNetCore.Mvc;
using PublicTools.Resources;
using ResponseFramework;

namespace MarketplaceShopWebAPI.Controllers
{
    //[Route("api/MarketPlaceComment/[action]")]
    //[ApiController]
    //public class MarketPlaceCommentController : ControllerBase
    //{
    //    private readonly ICommentService _service;

    //    #region [- ctor -]
    //    public MarketPlaceCommentController(ICommentService service)
    //    {
    //        _service = service;
    //    }
    //    #endregion

    //    #region [- Post() -]
    //    [HttpPost(Name = "PostComment")]
    //    public async Task<IActionResult> Post(PostCommentAppDto model)
    //    {
    //        if (model.CommentValue.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
    //        if (model.UserId.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
    //        if (model.Id.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
    //        if (model.ProductId.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
    //        var postResult = await _service.Post(model);
    //        return new JsonResult(postResult);
    //    }
    //    #endregion

    //    #region [- Delete() -]
    //    [HttpDelete(Name = "DeleteComment")]
    //    public async Task<IActionResult> Delete(DeleteCommentAppDto model)
    //    {
    //        if (model.Id.Equals(null)) return new JsonResult(new Response<object>(MessageResource.Error_ThisFieldIsMandatory));
    //        var deleteResponse = await _service.Delete(model);
    //        return new JsonResult(deleteResponse);
    //    }
    //    #endregion

    //    #region [- GetAll() -]
    //    [HttpGet(Name = "GetAllComment")]
    //    public async Task<IActionResult> GetAll()
    //    {
    //        var result = await _service.GetAll();
    //        return new JsonResult(result);
    //    }
    //    #endregion
    //}
}
