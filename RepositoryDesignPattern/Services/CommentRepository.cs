using System;
using System.Collections.Generic;
using System.Text;
using Domain.Aggregates.ProductAggregates;
using EFCore;

namespace RepositoryDesignPattern.Services
{
    public class CommentRepository :
        Frameworks.Bases.BaseRepository<MarketplaceDBContext, Comment, int>

    {
        #region [- ctor -]
        public CommentRepository(MarketplaceDBContext dbContext) : base(dbContext)
        {

        }
        #endregion

    }
}
