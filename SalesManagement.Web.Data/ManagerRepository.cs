using DSoft.Data;
using System;

namespace SalesManagement.Web.Data
{
    public interface IManagerRepository<TEntity> : IRepository<DataContext, TEntity>
        where TEntity : class, IEntity
    {
    }
    public interface IManagerRepository<TEntity, TKey> : IRepository<DataContext, TEntity, TKey>
        where TEntity : class, IEntity<TKey>
        where TKey : IEquatable<TKey>
    {
    }

    public class ManagerRepository<TEntity> : Repository<DataContext, TEntity>, IManagerRepository<TEntity>
         where TEntity : class, IEntity
    {
        public ManagerRepository(DataContext context) : base(context)
        {
        }
    }

    public class ManagerRepository<TEntity, TKey> : Repository<DataContext, TEntity, TKey>, IManagerRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>
        where TKey : IEquatable<TKey>
    {
        public ManagerRepository(DataContext context) : base(context)
        {
        }
    }
}
