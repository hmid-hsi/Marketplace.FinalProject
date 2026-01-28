using System;
using System.Collections.Generic;
using System.Text;
using Domain.Aggregates.ProductAggregates;
using EFCore;

namespace RepositoryDesignPattern.Services
{
    public class OrderRepository :

        Frameworks.Bases.BaseRepository<MarketplaceDBContext, Order, int>

    {
        #region [- ctor -]
        public OrderRepository(MarketplaceDBContext dbContext) : base(dbContext)
        {

        }
        #endregion
    }
}
