using Application.Dtos.InfrastructureDtos.CommentDtos;

namespace Application.Services.Contracts.InfrastructureContracts
{
    public interface ICommentService
    {
        Task<IResponse<object>> Post(PostCommentAppDto model, string userId);
        Task<IResponse<object>> Delete(DeleteCommentAppDto model, string userId);
        Task<IResponse<List<GetCommentAppDto>>> GetAll(int productId);
    }
}
