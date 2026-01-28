using Application.Dtos.InfrastructureDtos.OrderDtos;
using Application.Services.Contracts.InfrastructureContracts;
using Domain.Aggregates.ProductAggregates;
using Domain.Enums.InfrastructureEnums;
using PublicTools.Resources;
using RepositoryDesignPattern.Frameworks.Abstracts;

namespace Application.Services.InfrastructureServices
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Order, int> _repository;

        #region [- ctor -]
        public OrderService(IRepository<Order, int> repository)
        {
            _repository = repository;
        }
        #endregion

        #region [- Post -]
        public async Task<IResponse<object>> Post(PostOrderAppDto model, string userId)
        {
            #region [- Validation -]
            if (model?.OrderDetails == null || !model.OrderDetails.Any())
                return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);

            if (string.IsNullOrEmpty(userId))
                return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);
            #endregion

            #region [- Create Order -]
            var order = new Order
            {
                UserId = userId,
                OrderDetails = new List<OrderDetail>()
            };

            foreach (var item in model.OrderDetails)
            {
                order.OrderDetails.Add(new OrderDetail
                {
                    ProductId = item.ProductId,
                    UserId = userId, 
                    Quantity = item.Quantity,
                    Discount = item.Discount,
                    IsPaid = PurchaseState.Added
                });
            }
            #endregion

            #region [- Persist -]
            var result = await _repository.InsertAsync(order);
            if (!result.IsSuccessful)
                return new Response<object>(MessageResource.Error_FailProcess);
            #endregion

            #region [- Return -]
            return new Response<object>(
                new
                {
                    OrderId = order.Id,
                    ItemsCount = order.OrderDetails.Count
                },
                true,
                MessageResource.Info_SuccessfullProcess,
                string.Empty,
                HttpStatusCode.OK
            );
            #endregion
        }
        #endregion

        #region [- GetAll -]
        public async Task<IResponse<List<GetOrderAppDto>>> GetAll(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return new Response<List<GetOrderAppDto>>(MessageResource.Error_ThisFieldIsMandatory);

            var selectResult = await _repository.Select();
            if (!selectResult.IsSuccessful || selectResult.Result == null)
                return new Response<List<GetOrderAppDto>>(MessageResource.Error_FailProcess);

            var userOrders = selectResult.Result
                .Where(o => o.UserId == userId)
                .ToList();

            var response = userOrders.Select(o => new GetOrderAppDto
            {
                Id = o.Id,
                ItemsCount = o.OrderDetails.Count,
            }).ToList();

            return new Response<List<GetOrderAppDto>>(
                response,
                true,
                MessageResource.Info_SuccessfullProcess,
                string.Empty,
                HttpStatusCode.OK
            );
        }
        #endregion
    }
}
