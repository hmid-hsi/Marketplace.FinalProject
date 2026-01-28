using Domain.Aggregates.UserManagementAggregates;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PublicTools.Resources;
using RepositoryDesignPattern.Frameworks.Abstracts;
using ResponseFramework;

namespace RepositoryDesignPattern.Frameworks.Bases
{
    public class BaseRepository<TDbContext, TEntity, TPrimaryKey> : IRepository<TEntity, TPrimaryKey> where TEntity : class 
                                                                                                      where TDbContext : IdentityDbContext<User, Role, string,
                                                                                                 IdentityUserClaim<string>, UserRole, IdentityUserLogin<string>,
                                                                                                 IdentityRoleClaim<string>, IdentityUserToken<string>>
    {
        #region [- ctor -]
        public BaseRepository(TDbContext dbContext)
        {
            DbContext = dbContext;
            DbSet = dbContext.Set<TEntity>();
        }
        #endregion

        #region [- props -]

        protected virtual TDbContext DbContext { get; set; }
        protected virtual DbSet<TEntity> DbSet { get; set; }
        #endregion

        #region [- InsertAsync(T_Entity entity) -]
        public virtual async Task<IResponse<object>> InsertAsync(TEntity entity)
        {
            DbSet.Add(entity);
            await SaveChanges();
            return new Response<object>(entity);

        }
        #endregion

        #region [- UpdateAsync(T_Entity entity) -]
        public virtual async Task<IResponse<object>> UpdateAsync(TEntity entity)
        {
            DbSet.Attach(entity);
            DbContext.Entry(entity).State = EntityState.Modified;
            await SaveChanges();
            return new ResponseFramework.Response<object>(entity);
        }
        #endregion

        #region [- DeleteAsync(U_PrimaryKey id) -]
        public virtual async Task<IResponse<object>> DeleteAsync(TPrimaryKey id)
        {
            var entityToDelete = DbSet.FindAsync(id).Result;
            if (entityToDelete == null) return new ResponseFramework.Response<object>(MessageResource.Error_FailProcess);
            DbSet.Remove(entityToDelete);
            await SaveChanges();
            return new ResponseFramework.Response<object>(entityToDelete);
        }
        #endregion

        #region [- DeleteAsync(T_Entity entityToDelete) -]
        public virtual async Task<IResponse<object>> DeleteAsync(TEntity entityToDelete)
        {
            if (DbContext.Entry(entityToDelete).State == EntityState.Detached)
            {
                DbSet.Attach(entityToDelete);
            }
            DbSet.Remove(entityToDelete);
            await SaveChanges();
            return new ResponseFramework.Response<object>(entityToDelete);
        }
        #endregion

        #region [- Select() -]
        public virtual async Task<IResponse<List<TEntity>>> Select()
        {
            var q = await DbSet.AsNoTracking().ToListAsync();
            var response = new ResponseFramework.Response<List<TEntity>>(new List<TEntity>()) { Result = q };
            return response;
        }
        #endregion

        #region [- FindByIdAsync(TPrimaryKey id) -]
        public virtual async Task<IResponse<TEntity>> FindByIdAsync(TPrimaryKey? id)
        {
            var q = await DbSet.FindAsync(id);
            return q == null ? new ResponseFramework.Response<TEntity>(MessageResource.Error_FailProcess) : new ResponseFramework.Response<TEntity>(q);
        }
        #endregion

        #region [- SaveChanges() -]
        public async Task SaveChanges()
        {
            await DbContext.SaveChangesAsync();
        }
        #endregion
    }
}
