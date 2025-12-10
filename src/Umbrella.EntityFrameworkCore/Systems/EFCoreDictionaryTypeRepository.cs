using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Cache;
using Umbrella.EntityFrameworkCore;
using Umbrella.Enums;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Systems
{

    /// <summary>
    /// 字典类型仓储
    /// </summary>
    public class EFCoreDictionaryTypeRepository :EfCoreRepository<UmbrellaDbContext, DictionaryType, Guid>, IDictionaryTypeRepository
    {
        #region Fields
        private readonly IAbpMultiRedisCache _cache;
        #endregion

        #region Constructor

        public EFCoreDictionaryTypeRepository(IDbContextProvider<UmbrellaDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory) : base(dbContextProvider)
        {
            _cache = factory.Create(UmbrellaConst.CacheKey);
        }
        #endregion

        #region Methods

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<DictionaryType> InsertAsync(DictionaryType entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.DictionaryTypeConst.TagList);
            return result;
        }
        #endregion

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="entities"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task InsertManyAsync(IEnumerable<DictionaryType> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.DictionaryTypeConst.TagList);
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DeleteAsync(DictionaryType entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaConst.DictionaryTypeConst.TagList, UmbrellaConst.DictionaryTypeConst.Tag(entity.Id)]);
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DeleteAsync(Guid id, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(id, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.DictionaryTypeConst.TagList, UmbrellaConst.DictionaryTypeConst.Tag(id)]);
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DeleteAsync(Expression<Func<DictionaryType, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.DictionaryTypeConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.DictionaryTypeConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DeleteDirectAsync(Expression<Func<DictionaryType, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.DictionaryTypeConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.DictionaryTypeConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="entities"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DeleteManyAsync(IEnumerable<DictionaryType> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.DictionaryTypeConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.DictionaryTypeConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DeleteManyAsync(IEnumerable<Guid> ids, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteManyAsync(ids, autoSave, cancellationToken);

            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.DictionaryTypeConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.DictionaryTypeConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<DictionaryType> UpdateAsync(DictionaryType entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.DictionaryTypeConst.TagList, UmbrellaConst.DictionaryTypeConst.Tag(entity.Id)]);

            return result;
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="entities"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task UpdateManyAsync(IEnumerable<DictionaryType> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaConst.DictionaryTypeConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaConst.DictionaryTypeConst.TagList);
            await _cache.RemoveByTagAsync(updateTasks.ToArray());
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<DictionaryType> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.DictionaryTypeConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.DictionaryTypeConst.Tag(id) }
                );
            return cacheValue;
        }
        #endregion

        #region 获取数据列表

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<List<DictionaryType>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.DictionaryTypeConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.DictionaryTypeConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 获取数据列表

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<List<DictionaryType>> GetListAsync(Expression<Func<DictionaryType, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.DictionaryTypeConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.DictionaryTypeConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="skipCount"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<UmbrellaPagedResult<DictionaryType>> GetPagedListAsync(string keyword, string dicType, int? status, DateTime? startTime,DateTime? endTime,int skipCount, int maxResultCount, string sorting="", bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.DictionaryTypeConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, dicType, status, startTime, endTime, skipCount, maxResultCount, sorting, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    queryable = queryable
                        .WhereIf(!keyword.IsNullOrWhiteSpace(), c => (c.Name.Contains(keyword)))
                        .WhereIf(!dicType.IsNullOrWhiteSpace(), c => c.DictType == dicType)
                        .WhereIf(status.HasValue, c => c.Status == status)
                        .WhereIf(startTime.HasValue, c => c.CreationTime > startTime)
                        .WhereIf(endTime.HasValue, c => c.CreationTime <= endTime)
                        .OrderByDescending(e => e.CreationTime)
                        .OrderByIf<DictionaryType, IQueryable<DictionaryType>>(!sorting.IsNullOrWhiteSpace(), sorting);

                    var total = queryable.Count();

                    var list = await queryable.PageBy(skipCount, maxResultCount)
                        .ToListAsync(GetCancellationToken(cancellationToken));
                    return new UmbrellaPagedResult<DictionaryType>(total, list);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.DictionaryTypeConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 根据类型获取数据

        /// <summary>
        /// 根据类型获取数据
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<DictionaryType?> GetAsync(string type)
        {
            string cacheKey = UmbrellaConst.DictionaryTypeConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey("GetAsync", type));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    return await query.Where(c => c.DictType == type).FirstOrDefaultAsync();
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.DictionaryTypeConst.Tag(res.Id) }
                );
            return cacheValue;


        }
        #endregion

        #region 判断数据是否存在
        /// <summary>
        /// 判断数据是否存在
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<int> IsExist(Guid? id, string? name, string? type)
        {
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(type))
            {
                return (int)ExistStatusTypes.ParamError;
            }
            var result = (await GetQueryableAsync())
                .WhereIf(!string.IsNullOrEmpty(name),c=>c.Name == name)
                .WhereIf(!string.IsNullOrEmpty(type),c=>c.DictType == type).FirstOrDefault();
            if (result == null)
            {
                return (int)ExistStatusTypes.NotExists;
            }
            if (!id.HasValue || result.Id!= id)
            {
                return (int)ExistStatusTypes.Duplicate;
            }
            return (int)ExistStatusTypes.NotExists;
        }
        #endregion

        #endregion
    }
}
