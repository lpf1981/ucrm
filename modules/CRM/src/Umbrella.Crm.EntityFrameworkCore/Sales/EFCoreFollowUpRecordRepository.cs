using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Cache;
using Umbrella.Crm.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会跟踪日志仓储
    /// </summary>
    public class EFCoreFollowUpRecordRepository : EfCoreRepository<CrmDbContext, FollowUpRecord, Guid>, IFollowUpRecordRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreFollowUpRecordRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<FollowUpRecord> InsertAsync(FollowUpRecord entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.FollowUpRecordConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<FollowUpRecord> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.FollowUpRecordConst.TagList);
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
        public override async Task DeleteAsync(FollowUpRecord entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.FollowUpRecordConst.TagList, UmbrellaCrmConst.FollowUpRecordConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.FollowUpRecordConst.TagList, UmbrellaCrmConst.FollowUpRecordConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<FollowUpRecord, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.FollowUpRecordConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.FollowUpRecordConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<FollowUpRecord, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.FollowUpRecordConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.FollowUpRecordConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<FollowUpRecord> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.FollowUpRecordConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.FollowUpRecordConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.FollowUpRecordConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.FollowUpRecordConst.TagList);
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
        public override async Task<FollowUpRecord> UpdateAsync(FollowUpRecord entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.FollowUpRecordConst.TagList, UmbrellaCrmConst.FollowUpRecordConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<FollowUpRecord> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.FollowUpRecordConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.FollowUpRecordConst.TagList);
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
        public override async Task<FollowUpRecord> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.FollowUpRecordConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.FollowUpRecordConst.Tag(id)]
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
        public override async Task<List<FollowUpRecord>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.FollowUpRecordConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.FollowUpRecordConst.TagList]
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
        public override async Task<List<FollowUpRecord>> GetListAsync(Expression<Func<FollowUpRecord, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.FollowUpRecordConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.FollowUpRecordConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页信息</returns>
        public async Task<CrmPagedResult<FollowUpRecord>> GetPagedListAsync(Guid? bizId, int? bizType, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.FollowUpRecordConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(bizId, bizType, skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    queryable = queryable.WhereIf(bizType.HasValue, c => c.OpportunityId == bizId)
                                         .WhereIf(bizType.HasValue, c => c.DataType == bizType);

                    var total = queryable.Count();
                    var result = await queryable
                        .OrderByIf<FollowUpRecord, IQueryable<FollowUpRecord>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<FollowUpRecord>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.FollowUpRecordConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 根据类型和ID获取列表

        /// <summary>
        /// 根据类型和ID获取列表
        /// </summary>
        /// <param name="logsType"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<FollowUpRecord>> GetListAsync(int logsType, List<Guid> ids)
        {
            string cacheKey = UmbrellaCrmConst.FollowUpRecordConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(logsType, ids));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = await GetQueryableAsync();

                    return queryable.Where(c => c.LogsType == logsType && ids.Contains(c.Id)).ToList();
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                 tagSelector: res => [UmbrellaCrmConst.FollowUpRecordConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #endregion
    }
}
