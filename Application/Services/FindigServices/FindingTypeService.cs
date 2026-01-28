using Application.Dtos.FindingDtos.FindingTypeAppDtos;
using Application.Services.Contracts.FindingContracts;
using Domain.Aggregates.FindingAggregates;
using PublicTools.Resources;
using RepositoryDesignPattern.Frameworks.Abstracts;

namespace Application.Services.FindigServices
{
    public class FindingTypeService : IFindingTypeService
    {
        private readonly IRepository<FindingType, int> _repository;

        #region [- ctor -]
        public FindingTypeService(IRepository<FindingType, int> repository)
        {
            _repository = repository;
        }
        #endregion      

        #region [- Post() -]
        public async Task<IResponse<object>> Post(PostFindingTypeAppDto model)
        {
            #region [- Validating Request -]
            if (model.Title == string.Empty) return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);
            #endregion

            #region [- Task -]
            FindingType findingType = new();

            if (model.ParentId != null)
            {
                var parent = _repository.FindByIdAsync((int)model.ParentId).Result.Result;
                if (parent != null)
                {
                    findingType = new FindingType()
                    {
                        Title = model.Title,
                        Parent = parent,
                        Description = model.Description,
                    };
                }

            }
            else
            {
                findingType = new FindingType()
                {
                    Title = model.Title,
                    Parent = null!,
                    Description = model.Description,
                };
            }
            var result = await _repository.InsertAsync(findingType);
            if (!result.IsSuccessful) return new Response<object>(MessageResource.Error_FailProcess);
            #endregion

            #region [- Returning -] 
            return new Response<object>(
                   new PostFindingTypeResultAppDto()
                   {
                       Title = findingType.Title,
                       ParentId = findingType.ParentId,
                       Description = findingType.Description!,
                   }, true,
                   MessageResource.Info_SuccessfullProcess, string.Empty, HttpStatusCode.OK);
            #endregion
        }
        #endregion

        #region [- Put() -]
        public async Task<IResponse<object>> Put(PutFindingTypeAppDto model)
        {
            #region [- Validating Request -]
            if (model.Title == string.Empty) return new Response<object>(MessageResource.Error_ThisFieldIsMandatory);
            #endregion

            #region [- Task -]
            FindingType findingType = new();

            if (model.ParentId != null)
            {
                var parent = _repository.FindByIdAsync((int)model.ParentId).Result.Result;
                if (parent != null)
                    findingType = new FindingType()
                    {
                        Id = model.Id,
                        Title = model.Title,
                        Parent = parent,
                        Description = model.Description,
                    };
            }
            else
            {
                findingType = new FindingType()
                {
                    Id = model.Id,
                    Title = model.Title,
                    Parent = null!,
                    Description = model.Description,
                };
            }
            var result = await _repository.UpdateAsync(findingType);
            if (!result.IsSuccessful) return new Response<object>(MessageResource.Error_FailProcess);
            #endregion

            #region [- Returning -] 
            return new Response<object>(
                new PutFindingTypeResultAppDto()
                {
                    Title = findingType.Title,
                    ParentId = findingType.ParentId,
                    Description = findingType.Description,
                }, true,
                MessageResource.Info_SuccessfullProcess, string.Empty, HttpStatusCode.OK);
            #endregion
        }
        #endregion

        #region [- Delete() -]
        public async Task<IResponse<object>> Delete(DeleteFindingTypeAppDto model)
        {
            #region [-Checking Reference -]
            var parents = _repository.Select().Result.Result!.Where(p => p.ParentId == model.Id);
            if (parents.Any()) return new Response<object>(MessageResource.Error_ReferencedEntity);
            #endregion

            #region [- Task -]
            var result = await _repository.DeleteAsync(model.Id);
            if (!result.IsSuccessful) return new Response<object>(MessageResource.Error_FailProcess);
            #endregion

            #region [- Returning -]
            return new Response<object>(
                new DeleteFindingTypeResultAppDto()
                {
                    Id = model.Id,
                    Title = model.Title
                }, true, MessageResource.Info_SuccessfullProcess, string.Empty, HttpStatusCode.OK);
            #endregion
        }
        #endregion

        #region [- GetAll() -]
        public async Task<IResponse<List<GetFindingTypeAppDto>>> GetAll()
        {
            #region [- Task -]
            var selectResult = await _repository.Select();
            //todo fill up the 'path'
            if (!selectResult.IsSuccessful) return new Response<List<GetFindingTypeAppDto>>(MessageResource.Error_FailProcess);
            #endregion

            #region [- Returning -]
            if (selectResult.Result == null) return new Response<List<GetFindingTypeAppDto>>(MessageResource.Error_FailProcess);
            var response = selectResult.Result.Select(item => new GetFindingTypeAppDto()
            {
                Id = item.Id,
                Title = item.Title,
                ParentId = item.ParentId,
                Description = item.Description!,
            })
                .ToList();
            return new Response<List<GetFindingTypeAppDto>>(response, true, MessageResource.Info_SuccessfullProcess, string.Empty, HttpStatusCode.OK);
            #endregion
        }
        #endregion
    }
}
