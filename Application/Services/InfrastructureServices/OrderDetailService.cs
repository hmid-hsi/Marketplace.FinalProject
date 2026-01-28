using System.Net;
using Application.Dtos.InfrastructureDtos.OrderDetailDtos;
using Application.Services.Contracts.InfrastructureContracts;
using Domain.Aggregates.ProductAggregates;
using Domain.Aggregates.UserManagementAggregates;
using Domain.Enums.InfrastructureEnums;
using Microsoft.EntityFrameworkCore;
using PublicTools.Resources;
using RepositoryDesignPattern.Frameworks.Abstracts;

namespace Application.Services.InfrastructureServices
{
    public class OrderDetailService : IOrderDetailService
    {
        private readonly IRepository<OrderDetail, int> _repository;
        private readonly IRepository<Order, int> _orderRepository;

        public OrderDetailService(
            IRepository<OrderDetail, int> repository,
            IRepository<Order, int> orderRepository)
        {
            _repository = repository;
            _orderRepository = orderRepository;
        }

        #region [- Post -]
        public async Task<IResponse<object>> Post(PostOrderDetailAppDto model, string userId)
        {
            if (model == null || model.ProductId <= 0 || string.IsNullOrEmpty(userId) || model.Quantity <= 0)
                return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);

            var orderResult = await _orderRepository.Select();
            var order = orderResult.Result.FirstOrDefault(o => o.UserId == userId && !o.OrderDetails.Any(od => od.IsPaid == PurchaseState.Added));

            if (order == null)
            {
                order = new Order
                {
                    UserId = userId,
                    OrderDetails = new List<OrderDetail>()
                };
                await _orderRepository.InsertAsync(order);
            }

            var od = new OrderDetail
            {
                ProductId = model.ProductId,
                OrderId = order.Id,
                UserId = userId,        
                Quantity = model.Quantity,
                Discount = model.Discount,
                IsPaid = PurchaseState.Added
            };

            var result = await _repository.InsertAsync(od);
            if (!result.IsSuccessful)
                return new Response<object>(MessageResource.Error_FailProcess);

            return new Response<object>(
                new PostOrderDetailResultAppDto
                {
                    ProductId = od.ProductId,
                    Quantity = od.Quantity,
                    Discount = od.Discount
                },
                true,
                MessageResource.Info_SuccessfullProcess,
                string.Empty,
                HttpStatusCode.OK
            );
        }
        #endregion

        #region [- GetAll -]
        public async Task<IResponse<List<GetOrderDetailAppDto>>> GetAll(string userId)
        {
            var selectResult = await _repository.Select();
            if (!selectResult.IsSuccessful)
                return new Response<List<GetOrderDetailAppDto>>(MessageResource.Error_FailProcess);

            var response = selectResult.Result!
                .Where(od => od.UserId == userId) 
                .Select(od => new GetOrderDetailAppDto
                {
                    Id = od.Id,
                    ProductId = od.ProductId,
                    UserId = od.UserId,
                    OrderId = od.OrderId,
                    UserName = od.User?.UserName ?? string.Empty,
                    Quantity = od.Quantity,
                    Discount = od.Discount,
                    IsPaid = od.IsPaid
                }).ToList();

            return new Response<List<GetOrderDetailAppDto>>(
                response,
                true,
                MessageResource.Info_SuccessfullProcess,
                string.Empty,
                HttpStatusCode.OK
            );
        }
        #endregion

        #region [- Put -]
        public async Task<IResponse<object>> Put(PutOrderDetailAppDto model, string userId)
        {
            if (model == null || model.Id <= 0 || model.Quantity <= 0)
                return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);

            var selectResult = await _repository.Select();
            if (!selectResult.IsSuccessful || selectResult.Result == null)
                return new Response<object>(MessageResource.Error_FailProcess);

            var orderDetail = selectResult.Result.FirstOrDefault(od => od.Id == model.Id && od.UserId == userId);
            if (orderDetail == null)
                return new Response<object>("You are not authorized to update this item");

            orderDetail.Quantity = model.Quantity;
            orderDetail.IsPaid = model.IsPaid;

            var updateResult = await _repository.UpdateAsync(orderDetail);
            if (!updateResult.IsSuccessful)
                return new Response<object>(MessageResource.Error_FailProcess);

            return new Response<object>(
                new
                {
                    orderDetail.Id,
                    orderDetail.Quantity,
                    orderDetail.IsPaid
                },
                true,
                MessageResource.Info_SuccessfullProcess,
                string.Empty,
                HttpStatusCode.OK
            );
        }
        #endregion

        #region [- Delete -]
        public async Task<IResponse<object>> Delete(DeleteOrderDetailAppDto model, string userId)
        {
            if (model == null || model.Id <= 0)
                return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);

            var selectResult = await _repository.Select();
            if (!selectResult.IsSuccessful || selectResult.Result == null)
                return new Response<object>(MessageResource.Error_FailProcess);

            var orderDetail = selectResult.Result.FirstOrDefault(od => od.Id == model.Id && od.UserId == userId);
            if (orderDetail == null)
                return new Response<object>("You are not authorized to delete this item");

            var result = await _repository.DeleteAsync(orderDetail.Id);
            if (!result.IsSuccessful)
                return new Response<object>(MessageResource.Error_FailProcess);

            return new Response<object>(
                new { orderDetail.Id },
                true,
                MessageResource.Info_SuccessfullProcess,
                string.Empty,
                HttpStatusCode.OK
            );
        }
        #endregion
    }
}
