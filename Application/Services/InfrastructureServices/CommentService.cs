using System.Net;
using Application.Dtos.InfrastructureDtos.CommentDtos;
using Application.Services.Contracts.InfrastructureContracts;
using Application.Services.Contracts.UserManagementContracts;
using Domain.Aggregates.ProductAggregates;
using Domain.Aggregates.UserManagementAggregates;
using Microsoft.EntityFrameworkCore;
using PublicTools.Resources;
using RepositoryDesignPattern.Frameworks.Abstracts;
using RepositoryDesignPattern.Services;

namespace Application.Services.InfrastructureServices
{
    public class CommentService : ICommentService
    {
        private readonly IRepository<Comment, int> _repository;
        private readonly Lazy<IRepository<Product, int>> _productRepository;
        private readonly IUserService _userService; 

        public CommentService(
            IRepository<Comment, int> repository,
            Lazy<IRepository<Product, int>> productRepository,
            IUserService userService)
        {
            _repository = repository;
            _productRepository = productRepository;
            _userService = userService;
        }
        #region Post
        public async Task<IResponse<object>> Post(PostCommentAppDto model, string userId)
        {
            if (model == null || model.ProductId <= 0 || string.IsNullOrWhiteSpace(model.CommentValue) || string.IsNullOrEmpty(userId))
                return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);

            var comment = new Comment
            {
                ProductId = model.ProductId,
                UserId = userId,
                CommentValue = model.CommentValue
            };

            var result = await _repository.InsertAsync(comment);
            if (!result.IsSuccessful)
                return new Response<object>(MessageResource.Error_FailProcess);

            return new Response<object>(
                new PostCommentResultAppDto
                {
                    Id = comment.Id,
                    ProductId = comment.ProductId,
                    CommentValue = comment.CommentValue
                },
                true,
                MessageResource.Info_SuccessfullProcess,
                string.Empty,
                HttpStatusCode.OK
            );
        }
        #endregion

        #region Delete
        public async Task<IResponse<object>> Delete(DeleteCommentAppDto model, string userId)
        {
            if (model == null || model.Id <= 0)
                return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);

            var selectResult = await _repository.Select();
            var comment = selectResult.Result?
                .FirstOrDefault(c => c.Id == model.Id && c.UserId == userId);

            if (comment == null)
                return new Response<object>(MessageResource.Error_FailProcess);

            var result = await _repository.DeleteAsync(comment.Id);
            if (!result.IsSuccessful)
                return new Response<object>(MessageResource.Error_FailProcess);

            return new Response<object>(
                new { comment.Id },
                true,
                MessageResource.Info_SuccessfullProcess,
                string.Empty,
                HttpStatusCode.OK
            );
        }
        #endregion
        public async Task<IResponse<List<GetCommentAppDto>>> GetAll(int productId)
        {
            if (productId <= 0)
                return new Response<List<GetCommentAppDto>>(
                    new List<GetCommentAppDto>(),
                    false,
                    "Invalid ProductId",
                    string.Empty,
                    HttpStatusCode.BadRequest
                );

            var commentsResult = await _repository.Select();
            if (!commentsResult.IsSuccessful || commentsResult.Result == null)
                return new Response<List<GetCommentAppDto>>(
                    new List<GetCommentAppDto>(),
                    false,
                    "Failed to get comments",
                    string.Empty,
                    HttpStatusCode.InternalServerError
                );

            // Get all users using UserService
            var usersResult = await _userService.GetAll();
            if (!usersResult.IsSuccessful || usersResult.Result == null)
                return new Response<List<GetCommentAppDto>>(
                    new List<GetCommentAppDto>(),
                    false,
                    "Failed to get users",
                    string.Empty,
                    HttpStatusCode.InternalServerError
                );

            var userDict = usersResult.Result.ToDictionary(u => u.Id, u => u.UserName);

            var response = commentsResult.Result
                .Where(c => c.ProductId == productId)
                .Select(c => new GetCommentAppDto
                {
                    Id = c.Id,
                    ProductId = c.ProductId,
                    UserName = userDict.ContainsKey(c.UserId) ? userDict[c.UserId] : "Unknown",
                    CommentValue = c.CommentValue
                })
                .ToList();

            return new Response<List<GetCommentAppDto>>(
                response,
                true,
                "Comments fetched successfully",
                string.Empty,
                HttpStatusCode.OK
            );
        }

    }
}

