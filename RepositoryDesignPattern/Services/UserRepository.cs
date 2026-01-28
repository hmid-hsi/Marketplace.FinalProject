using System;
using System.Collections.Generic;
using System.Text;
using Domain.Aggregates.ProductAggregates;
using Domain.Aggregates.UserManagementAggregates;
using EFCore;
using Microsoft.EntityFrameworkCore;
using ResponseFramework;

namespace RepositoryDesignPattern.Services
{
    public class UserRepository :
        Frameworks.Bases.BaseRepository<MarketplaceDBContext, User, string>

    {
        #region [- ctor -]
        public UserRepository(MarketplaceDBContext dbContext) : base(dbContext)
        {

        }
        #endregion

    }
}
