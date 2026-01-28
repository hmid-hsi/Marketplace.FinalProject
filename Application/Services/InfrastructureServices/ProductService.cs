using Application.Dtos.InfrastructureDtos.ProductDtos;
using Application.Services.Contracts.InfrastructureContracts;
using Domain.Aggregates.ProductAggregates;
using PublicTools.Resources;
using RepositoryDesignPattern.Frameworks.Abstracts;

namespace Application.Services.InfrastructureServices
{
    public class ProductService : IProductService
    {
        private readonly IRepository<Product, int> _repository;

        #region [- ctor -]
        public ProductService(IRepository<Product, int> repository)
        {
            _repository = repository;
        }
        #endregion

        #region [- Post() -]
        public async Task<IResponse<object>> Post(PostProductAppDto model)
        {
            #region [- Validating Request -]
            if (model.Title == string.Empty) return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);
            if (model.CategoryTitle.Equals(null)) return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);
            if (model.Description.Equals(null)) return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);
            if (model.Quantity.Equals(null)) return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);
            if (model.UnitPrice.Equals(null)) return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);
            if (model.Rate.Equals(null)) return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);
            #endregion

            #region [- Task -]
            Product product = new();
            product = new Product()
            {
                Title = model.Title,
                CategoryTitle = model.CategoryTitle,
                Description = model.Description,
                Quantity = model.Quantity,
                UnitPrice = model.UnitPrice,
                Rate = model.Rate
            };
            var result = await _repository.InsertAsync(product);
            if (!result.IsSuccessful) return new Response<object>(MessageResource.Error_FailProcess);
            #endregion

            #region [- Returning -] 
            return new Response<object>(
                   new PostProductResultAppDto()
                   {
                       Title = product.Title,
                       CategoryTitle = product.CategoryTitle,
                       Description = product.Description,
                       Quantity = product.Quantity,
                       UnitPrice = product.UnitPrice,
                       Rate = product.Rate
                   }, true,
                   MessageResource.Info_SuccessfullProcess, string.Empty, HttpStatusCode.OK);
            #endregion
        }
        #endregion

        #region [- Put() -]
        public async Task<IResponse<object>> Put(PutProductAppDto model)
        {
            #region [- Validate -]
            if (string.IsNullOrWhiteSpace(model.Title))
                return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);
            #endregion

            #region [- Create product with ID -]
            var product = new Product
            {
                Id = model.Id,                    
                Title = model.Title,
                CategoryTitle = model.CategoryTitle,
                Description = model.Description,
                Quantity = model.Quantity,
                UnitPrice = model.UnitPrice,
                Rate = model.Rate
            };
            #endregion

            #region [- Update without querying -]
            var result = await _repository.UpdateAsync(product);

            if (!result.IsSuccessful)
                return new Response<object>(MessageResource.Error_FailProcess);
            #endregion

            #region [- Return -]
            return new Response<object>(
                new PutProductResultAppDto()
                {
                    Title = product.Title,
                    CategoryTitle = product.CategoryTitle,
                    Description = product.Description,
                    Quantity = product.Quantity,
                    UnitPrice = product.UnitPrice,
                    Rate = product.Rate
                },
                true,
                MessageResource.Info_SuccessfullProcess,
                string.Empty,
                HttpStatusCode.OK
            );
            #endregion
        }
        #endregion

        #region [- Delete() -]
        public async Task<IResponse<object>> Delete(DeleteProductAppDto model)
        {

            #region [- Validating Request -]
            if (model.Id.Equals(null)) return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);
            #endregion

            #region [- Task -]
            var result = await _repository.DeleteAsync(model.Id);
            if (!result.IsSuccessful) return new Response<object>(MessageResource.Error_FailProcess);
            #endregion

            #region [- Returning -]
            return new Response<object>(
                new DeleteProductResultAppDto()
                {
                    Id = model.Id,
                }, true, MessageResource.Info_SuccessfullProcess, string.Empty, HttpStatusCode.OK);
            #endregion
        }
        #endregion

        #region [- GetAll() -]
        public async Task<IResponse<List<GetProductAppDto>>> GetAll()
        {
            #region [- Task -]
            var selectResult = await _repository.Select();
            if (!selectResult.IsSuccessful) return new Response<List<GetProductAppDto>>(MessageResource.Error_FailProcess);
            #endregion

            #region [- Returning -]
            var response = selectResult.Result!.Select(item => new GetProductAppDto()
            {
                Id = item.Id,
                Title = item.Title,
                CategoryTitle = item.CategoryTitle,
                Description = item.Description,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Rate = item.Rate
            })
                .ToList();
            return new Response<List<GetProductAppDto>>(response, true, MessageResource.Info_SuccessfullProcess, string.Empty, HttpStatusCode.OK);
            #endregion
        }
        #endregion
    }
}
