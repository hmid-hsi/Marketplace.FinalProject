using Domain.Aggregates.FindingAggregates;
using EFCore;

namespace RepositoryDesignPattern.Services
{
    public class FindingTypeRepository :

        Frameworks.Bases.BaseRepository<MarketplaceDBContext, FindingType, int>

    {
        #region [- ctor -]
        public FindingTypeRepository(MarketplaceDBContext dbContext) : base(dbContext)
        {

        }
        #endregion
    }
}
