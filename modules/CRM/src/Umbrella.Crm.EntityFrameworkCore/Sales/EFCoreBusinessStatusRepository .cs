using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Umbrella.Cache;
using Umbrella.Crm.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.Sales
{
    public class EFCoreBusinessStatusRepository : EfCoreRepository<CrmDbContext, BusinessStatus, Guid>, IBusinessStatusRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreBusinessStatusRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
            : base(dbContextProvider)
        {
            _cache = factory.Create(UmbrellaCrmConst.CacheKey);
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
        public override async Task<BusinessStatus> InsertAsync(BusinessStatus entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.BusinessStatusConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<BusinessStatus> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.BusinessStatusConst.TagList);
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
        public override async Task DeleteAsync(BusinessStatus entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.BusinessStatusConst.TagList, UmbrellaCrmConst.BusinessStatusConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.BusinessStatusConst.TagList, UmbrellaCrmConst.BusinessStatusConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<BusinessStatus, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.BusinessStatusConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.BusinessStatusConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<BusinessStatus, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.BusinessStatusConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.BusinessStatusConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<BusinessStatus> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.BusinessStatusConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.BusinessStatusConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.BusinessStatusConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.BusinessStatusConst.TagList);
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
        public override async Task<BusinessStatus> UpdateAsync(BusinessStatus entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.BusinessStatusConst.TagList, UmbrellaCrmConst.BusinessStatusConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<BusinessStatus> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.BusinessStatusConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.BusinessStatusConst.TagList);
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
        public override async Task<BusinessStatus> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.BusinessStatusConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.BusinessStatusConst.Tag(id)]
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
        public override async Task<List<BusinessStatus>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.BusinessStatusConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                 tagSelector: res => [UmbrellaCrmConst.BusinessStatusConst.TagList]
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
        public override async Task<List<BusinessStatus>> GetListAsync(Expression<Func<BusinessStatus, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.BusinessStatusConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.BusinessStatusConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 根据名字获取实体

        /// <summary>
        /// 根据名字获取实体
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<BusinessStatus> GetAsync(string name)
        {
            string cacheKey = UmbrellaCrmConst.BusinessStatusConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(name));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();

                    return query.Where(c => c.StatusName == name).FirstOrDefault();
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.BusinessStatusConst.Tag(res.Id)]
                );
            return cacheValue;

        }
        #endregion

        #region 根据类型和ID获取实体

        /// <summary>
        /// 根据类型和ID获取实体
        /// </summary>
        /// <param name="typeId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<BusinessStatus> GetByTypeIdAndId(Guid typeId, Guid id)
        {
            string cacheKey = UmbrellaCrmConst.BusinessStatusConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(typeId,id));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();

                    return query.Where(c => c.TypeId == typeId && c.Id == id).FirstOrDefault();
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.BusinessStatusConst.Tag(res.Id)]
                );
            return cacheValue;

        }
        #endregion

        #region  分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<CrmPagedResult<BusinessStatus>> GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.BusinessStatusConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    var total = queryable.Count();
                    var result = await queryable
                        .OrderByIf<BusinessStatus, IQueryable<BusinessStatus>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<BusinessStatus>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.BusinessStatusConst.TagList]
                );
            return cacheValue;

        }
        #endregion

        #region 根据类型删除数据

        /// <summary>
        /// 根据类型删除数据
        /// </summary>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public async Task DeleteByTypeId(Guid typeId)
        {
            var ids = (await GetQueryableAsync()).Where(c=>c.TypeId == typeId).Select(c=>c.Id).ToList();

            await base.DeleteAsync(c=>c.TypeId == typeId);

            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.BusinessStatusConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.BusinessStatusConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #region 根据类型获取列表

        /// <summary>
        /// 根据类型获取列表
        /// </summary>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public async Task<List<BusinessStatus>> GetListByTypeAsync(Guid typeId)
        {
            string cacheKey = UmbrellaCrmConst.BusinessStatusConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(typeId));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();

                    return query.Where(c => c.TypeId == typeId).ToList();
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.BusinessStatusConst.TagList]
                );
            return cacheValue;

        }
        #endregion

        #endregion
    }
}
