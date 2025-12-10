using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Cache;
using Umbrella.Crm.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.System
{
    /// <summary>
    /// 操作日志仓储
    /// </summary>
    public class EFCoreOperateLogRepository : EfCoreRepository<CrmDbContext, OperateLog, Guid>, IOperateLogRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreOperateLogRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<OperateLog> InsertAsync(OperateLog entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.OperateLogConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<OperateLog> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.OperateLogConst.TagList);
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
        public override async Task DeleteAsync(OperateLog entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.OperateLogConst.TagList, UmbrellaCrmConst.OperateLogConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.OperateLogConst.TagList, UmbrellaCrmConst.OperateLogConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<OperateLog, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.OperateLogConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.OperateLogConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<OperateLog, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.OperateLogConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.OperateLogConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<OperateLog> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.OperateLogConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.OperateLogConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.OperateLogConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.OperateLogConst.TagList);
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
        public override async Task<OperateLog> UpdateAsync(OperateLog entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.OperateLogConst.TagList, UmbrellaCrmConst.OperateLogConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<OperateLog> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.OperateLogConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.OperateLogConst.TagList);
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
        public override async Task<OperateLog> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.OperateLogConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.OperateLogConst.Tag(id)]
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
        public override async Task<List<OperateLog>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.OperateLogConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.OperateLogConst.TagList]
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
        public override async Task<List<OperateLog>> GetListAsync(Expression<Func<OperateLog, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.OperateLogConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.OperateLogConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 按条件查询信息

        /// <summary>
        /// 按条件查询信息
        /// </summary>
        /// <param name="dataId">数据ID</param>
        /// <param name="dataType">类型</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页信息</returns>
        public async Task<CrmPagedResult<OperateLog>> GetPagedListAsync(Guid? dataId, int? dataType, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {

            string cacheKey = UmbrellaCrmConst.OperateLogConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(dataId, dataType, skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    queryable = queryable
                                .WhereIf(dataId.HasValue, t => t.DataId == dataId)
                                .WhereIf(dataType.HasValue, t => t.DataType == dataType);
                    var total = queryable.Count();

                    var result = await queryable
                        .OrderByIf<OperateLog, IQueryable<OperateLog>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<OperateLog>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.OperateLogConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #endregion
    }
}
