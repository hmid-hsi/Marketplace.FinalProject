using System;
using System.Collections.Generic;
using System.Text;
using Domain.Aggregates.ProductAggregates;
using EFCore;
using Microsoft.EntityFrameworkCore;
using RepositoryDesignPattern.Frameworks.Abstracts;
using RepositoryDesignPattern.Frameworks.Bases;
using ResponseFramework;

namespace RepositoryDesignPattern.Services
{
    public class ProductRepository :
        Frameworks.Bases.BaseRepository<MarketplaceDBContext, Product, int>

    {
        #region [- ctor -]
        public ProductRepository(MarketplaceDBContext dbContext) : base(dbContext)
        {

        }
        #endregion

        #region [- Select() -]
        public override async Task<IResponse<List<Product>>> Select()
        {
            var q = await DbSet.AsNoTracking().ToListAsync();
            var response = new Response<List<Product>>(new List<Product>()) { Result = q };
            return response;
        }
        #endregion
    }
}
