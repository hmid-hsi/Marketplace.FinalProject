using Domain.Aggregates.ProductAggregates;
using EFCore;

namespace RepositoryDesignPattern.Services
{
    public class OrderDetailRepository :
    
        Frameworks.Bases.BaseRepository<MarketplaceDBContext, OrderDetail, int>

    {
        #region [- ctor -]
        public OrderDetailRepository(MarketplaceDBContext dbContext) : base(dbContext)
        {

        }
        #endregion
    }
}
