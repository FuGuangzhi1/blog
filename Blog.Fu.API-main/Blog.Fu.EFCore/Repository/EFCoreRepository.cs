using Blog.Fu.Common.Extensions;
using Blog.Fu.Common.Helper.GuidTool;
using Blog.Fu.Common.Helper.Linq;
using Blog.Fu.EFCore.Exceptions;
using Blog.Fu.EFCore.Extension;
using Blog.Fu.EFCore.Extension.Entities;
using Blog.Fu.Entities.DomainModels;

using System.Linq.Dynamic.Core;
using System.Reflection;

namespace Blog.Fu.EFCore.Repository;

/// <summary>
/// 
/// </summary>
/// <param name="dBContext"></param>
public abstract class EFCoreRepository(BlogDBContext dBContext)
{
    protected BlogDBContext dBContext = dBContext;
    /// <summary>
    /// Add data in  table
    /// 添加数据
    /// </summary>
    /// <param name="entity">T</param>

    protected virtual async Task AddAsync<TEntity>(TEntity entity)
        where TEntity : BaseModel, new()
    {
        dBContext.Entry(entity).State = EntityState.Added;
        _ = await dBContext.SaveChangesAsync();
    }

    /// <summary>
    /// Batch add data in table
    /// 批量添加数据
    /// </summary>
    /// <param name="entities">T list</param>

    protected virtual async Task AddRangeAsync<TEntity>(IEnumerable<TEntity> entities)
        where TEntity : BaseModel, new()
    {
        entities.MyForEach(e =>
        {
            e.ID = null;
            dBContext.Entry(e).State = EntityState.Added;
        });
        
        _ = await dBContext.SaveChangesAsync();
    }

    /// <summary>
    /// Soft delete data in  table
    /// 软删除数据
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="id">Primary key</param>
    /// <returns></returns>
    /// <exception cref="DeleteException"></exception>
    protected virtual async Task SoftDeleteAsync<TEntity>(Guid id)
        where TEntity : BaseModel, new()
    {
        if (id == Guid.Empty)
        {
            throw new GuidException();
        }

        TEntity? entity = await dBContext.Set<TEntity>().FirstOrDefaultAsync(e => e.ID == id);
        _ = entity ?? throw new DeleteException();
        dBContext.Set<TEntity>().SoftDelete(entity);
        _ = await dBContext.SaveChangesAsync();
    }

    /// <summary>
    /// Batch soft delete data in  table
    /// 批量软删除数据
    /// </summary>
    /// <param name="ids">Primary key lsit</param>
    /// <exception cref="DeleteException"></exception>

    protected virtual async Task<IEnumerable<Guid>> SoftDeleteAsync<TEntity>(IEnumerable<Guid> ids)
        where TEntity : BaseModel, new()
    {
        List<TEntity> t = await dBContext
            .Set<TEntity>()
            .Where(e => ids.Select(GuidHelper.ToGuidNull).Contains(e.ID))
            .ToListAsync();
        if (t is { Count: 0 })
        {
            throw new DeleteException();
        }

        t.MyForEach(dBContext.Set<TEntity>().SoftDelete);
        _ = await dBContext.SaveChangesAsync();
        return t.Select(e => e.ID.ToGuid());
    }

    /// <summary>
    /// Delete data in  table
    /// 删除数据
    /// </summary>
    /// <param name="id">Primary key</param>
    /// <exception cref="DeleteException"></exception>

    protected virtual async Task RemoveAsync<TEntity>(Guid id)
        where TEntity : BaseModel, new()
    {
        if (id == Guid.Empty)
        {
            throw new GuidException();
        }

        TEntity? entity = await dBContext.Set<TEntity>().FirstOrDefaultAsync(e => e.ID == id);
        _ = entity ?? throw new DeleteException();
        dBContext.Entry(entity).State = EntityState.Deleted;
        _ = await dBContext.SaveChangesAsync();
    }

    /// <summary>
    /// Batch delete data in  table
    /// 批量删除数据
    /// </summary>
    /// <param name="ids">Primary key list</param>

    /// <exception cref="DeleteException"></exception>
    protected virtual async Task<IEnumerable<Guid>> RemoveAsync<TEntity>(IEnumerable<Guid> ids)
        where TEntity : BaseModel, new()
    {
        List<TEntity> entities = await dBContext
            .Set<TEntity>()
            .Where(e => ids.Select(GuidHelper.ToGuidNull).Contains(e.ID))
            .ToListAsync();
        if (entities is { Count: 0 })
        {
            throw new DeleteException();
        }

        entities.MyForEach(entity => dBContext.Entry(entity).State = EntityState.Deleted);
        _ = await dBContext.SaveChangesAsync();
        return entities.Select(e => e.ID.ToGuid());
    }

    /// <summary>
    /// Edit data in  table
    /// 修改数据
    /// </summary>
    /// <param name="entity">T</param>
    /// <exception cref="UpdateException"></exception>

    protected virtual async Task EditAsync<TEntity>(TEntity entity)
        where TEntity : BaseModel, new()
    {
        if (entity.ID == Guid.Empty || entity.ID == null)
        {
            throw new GuidException();
        }

        TEntity? oldEntity = await dBContext
            .Set<TEntity>()
            .FirstOrDefaultAsync(e => e.ID == entity.ID);
        _ = oldEntity ?? throw new UpdateException();
        PropertyInfo[] entityProperties = entity.GetType().GetProperties();
        System.Reflection.PropertyInfo[] oldEntityProperties = oldEntity.GetType().GetProperties();
        _ = dBContext.Attach(entity);
        foreach (System.Reflection.PropertyInfo property in entityProperties)
        {
            foreach (System.Reflection.PropertyInfo oldProperty in oldEntityProperties)
            {
                if (property.Name.Equals(oldProperty.Name))
                {
                    dBContext.Entry(entity).Property(property.Name).IsModified = (property.GetValue(entity)?.Equals(oldProperty.GetValue(oldEntity))) != true;
                    continue;
                }
            }
        }
        _ = await dBContext.SaveChangesAsync();
    }
    /// <summary>
    /// Edit data in  table
    /// 改变需要修改的字段状态
    /// </summary>
    /// <param name="entity">T</param>
    /// <exception cref="UpdateException"></exception>

    protected virtual void Edit<TEntity>(TEntity entity, TEntity oldEntity)
        where TEntity : BaseModel, new()
    {
        if (entity.ID == Guid.Empty || entity.ID == null)
        {
            throw new GuidException();
        }

        _ = oldEntity ?? throw new UpdateException();
        PropertyInfo[] entityProperties = entity.GetType().GetProperties();
        PropertyInfo[] oldEntityProperties = oldEntity.GetType().GetProperties();
        _ = dBContext.Attach(entity);
        foreach (PropertyInfo property in entityProperties)
        {
            foreach (PropertyInfo oldProperty in oldEntityProperties)
            {
                if (property.Name.Equals(oldProperty.Name))
                {
                    dBContext.Entry(entity).Property(property.Name).IsModified = (property.GetValue(entity)?.Equals(oldProperty.GetValue(oldEntity))) != true;
                    continue;
                }
            }
        }
    }
    /// <summary>
    /// Batch edit data in  table
    /// 批量修改数据
    /// </summary>
    /// <param name="entities">T</param>
    /// <exception cref="UpdateException"></exception>

    protected virtual async Task<IEnumerable<Guid>> EditAsync<TEntity>(
        IEnumerable<TEntity> entities
    )
        where TEntity : BaseModel, new()
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 18:50
        // 修改内容：原实现查询后拿集合里每个实体和它自己比较（永远判定“未修改”），而且全程没有 SaveChanges，
        //           批量编辑实际不会落库。改为按 ID 取出被跟踪实体，用传入值覆盖、保留审计字段，最后统一保存。
        List<TEntity> incomingList = entities.Where(x => x.ID is not null).ToList();
        if (incomingList.Count == 0)
        {
            throw new UpdateException();
        }

        List<Guid> ids = incomingList.Select(x => x.ID!.Value).Distinct().ToList();
        List<TEntity> oldEntities = await dBContext
            .Set<TEntity>()
            .Where(e => ids.Contains(e.ID!.Value))
            .ToListAsync();
        if (oldEntities.Count == 0)
        {
            throw new UpdateException();
        }

        Dictionary<Guid, TEntity> oldById = oldEntities.ToDictionary(x => x.ID!.Value);
        foreach (TEntity incoming in incomingList)
        {
            if (!oldById.TryGetValue(incoming.ID!.Value, out TEntity? oldEntity))
            {
                continue;
            }

            DateTime createTime = oldEntity.CreateTime;
            Guid? creatorId = oldEntity.CreatorID;
            string? creator = oldEntity.Creator;
            bool isDeleted = oldEntity.IsDeleted;

            dBContext.Entry(oldEntity).CurrentValues.SetValues(incoming);

            oldEntity.CreateTime = createTime;
            oldEntity.CreatorID = creatorId;
            oldEntity.Creator = creator;
            oldEntity.IsDeleted = isDeleted;
            oldEntity.UpdateTime = DateTime.Now;
        }

        _ = await dBContext.SaveChangesAsync();
        return oldEntities.Select(e => e.ID.ToGuid());
    }

    /// <summary>
    /// Fuzzy query based on conditions in  table
    /// 根据条件数据 条件是JSON格式
    /// </summary>
    /// <param name="jsonWhere">Query where</param>
    protected virtual async Task<(List<dynamic>, int)> QueryAsync<TEntity>(string jsonWhere)
        where TEntity : BaseModel, new()
    {
        (string predicate, object[] args, DefaultSQLWhere sQLWhere) = jsonWhere.JsonToSqlWherePlus<TEntity>();
        IQueryable<TEntity> data = dBContext
            .Set<TEntity>()
            .WhereIf(predicate.IsNullOrEmpty(), predicate: predicate, args);

        List<dynamic> dataResult = await data
            .ToPage(sQLWhere: sQLWhere)
            .ToDynamicListAsync();
        int dataCount = await data.CountAsync();

        return (dataResult, dataCount);
    }
}
