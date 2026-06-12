using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using SecureFlight.Core.Interfaces;

namespace SecureFlight.Core.Services;

public class BaseService<TEntity>(IRepository<TEntity> repository) : IService<TEntity>
    where TEntity : class
{
    public async Task<OperationResult<IReadOnlyList<TEntity>>> GetAllAsync()
    {
        return OperationResult<IReadOnlyList<TEntity>>.Success(await repository.GetAllAsync());
    }

    public async Task<OperationResult<IReadOnlyList<TEntity>>> FilterAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return OperationResult<IReadOnlyList<TEntity>>.Success(await repository.FilterAsync(predicate));
    }

    public async Task<OperationResult<TEntity>> FindAsync(params object[] keyValues)
    {
        var entity = await repository.GetByIdAsync(keyValues);
        return entity is null ?
            OperationResult<TEntity>.NotFound($"Entity with key values {string.Join(", ", keyValues)} was not found") :
            OperationResult<TEntity>.Success(entity);
    }

    public async Task<OperationResult<TEntity>> CreateAsync(TEntity entity, params object[] keyValues)
    {
        var existing = await repository.GetByIdAsync(keyValues);

        if (existing is not null)
            return OperationResult<TEntity>.Conflict($"Entity with key values {string.Join(", ", keyValues)} already exists");

        repository.Create(entity);
        await repository.SaveChangesAsync();

        return OperationResult<TEntity>.Success(entity);
    }

    public async Task<OperationResult<TEntity>> UpdateAsync(TEntity entity, params object[] keyValues)
    {
        var existing = await repository.GetByIdAsync(keyValues);

        if (existing is null)
            return OperationResult<TEntity>.NotFound($"Entity with key values {string.Join(", ", keyValues)} was not found");

        repository.Update(entity);
        await repository.SaveChangesAsync();

        return OperationResult<TEntity>.Success(entity);
    }

    public async Task<OperationResult<TEntity>> DeleteAsync(params object[] keyValues)
    {
        var entity = await repository.GetByIdAsync(keyValues);

        if (entity is null)
            return OperationResult<TEntity>.NotFound($"Entity with key values {string.Join(", ", keyValues)} was not found");

        repository.Delete(entity);
        await repository.SaveChangesAsync();

        return OperationResult<TEntity>.Success(entity);
    }
}