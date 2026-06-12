using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SecureFlight.Core.Interfaces;

public interface IRepository<TEntity>
    where TEntity : class
{
    TEntity Create(TEntity entity);

    TEntity Update(TEntity entity);

    void Delete(TEntity entity);

    Task<IReadOnlyList<TEntity>> GetAllAsync();

    Task<TEntity> GetByIdAsync(params object[] keyValues);

    Task<IReadOnlyList<TEntity>> FilterAsync(Expression<Func<TEntity, bool>> predicate);

    Task<int> SaveChangesAsync();
}