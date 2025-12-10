using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Cache;
using Umbrella.Crm.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.Customers
{
    public class EFCoreAuditDailyLogRepository : EfCoreRepository<CrmDbContext, AuditDailyLog, Guid>, IAuditDailylogRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreAuditDailyLogRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        /// <param name="entity">实体类</param>
        /// <param name="autoSave">自动保存</param>
        /// <param name="cancellationToken">取消操作</param>
        /// <returns>返回插入的数据</returns>
        public override async Task<AuditDailyLog> InsertAsync(AuditDailyLog entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var query = await GetQueryableAsync();

            // 有数据
            if (query.Any(c => c.DailyLogsId == entity.DailyLogsId && c.ReceiverId == entity.ReceiverId))
            {
                throw new Exception();
            }
            var dailyQuery = (await GetDbContextAsync()).Set<DailyLogs>();
            var daily = dailyQuery.Where(c => c.Id == entity.DailyLogsId).FirstOrDefault();
            if (daily == null)
            {
                return new AuditDailyLog();
            }

            daily.LastRespond = entity.Respond;
            daily.LastResponderId = entity.ReceiverId.Value;
            daily.LastRespondTime = DateTime.Now;

            var score = query.Where(c => c.DailyLogsId == entity.DailyLogsId).Sum(c => c.Score);
            var count = query.Where(c => c.DailyLogsId == entity.DailyLogsId).Count();
            daily.Score = (score + entity.Score) / (count + 1);
            dailyQuery.Update(daily);

            var result = await base.InsertAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync(UmbrellaCrmConst.AuditDailyLogConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<AuditDailyLog> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.AuditDailyLogConst.TagList);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.AuditDailyLogConst.TagList, UmbrellaCrmConst.AuditDailyLogConst.Tag(id)]);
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
        public override async Task DeleteAsync(AuditDailyLog entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.AuditDailyLogConst.TagList, UmbrellaCrmConst.AuditDailyLogConst.Tag(entity.Id)]);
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
        public override async Task DeleteAsync(Expression<Func<AuditDailyLog, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await(await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.AuditDailyLogConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.AuditDailyLogConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<AuditDailyLog, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await(await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 3. 删除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.AuditDailyLogConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.AuditDailyLogConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<AuditDailyLog> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.AuditDailyLogConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.AuditDailyLogConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.AuditDailyLogConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.AuditDailyLogConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());

        }
        #endregion

        #region 获取列表

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<List<AuditDailyLog>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.AuditDailyLogConst.TagListByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector:res => new[] { UmbrellaCrmConst.AuditDailyLogConst.TagList }
                );
            return cacheValue;      
        }
        #endregion

        #region 获取列表

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<List<AuditDailyLog>> GetListAsync(Expression<Func<AuditDailyLog, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {

            string cacheKey = UmbrellaCrmConst.AuditDailyLogConst.TagListByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.AuditDailyLogConst.TagList }
                );
            return cacheValue;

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
        public override async Task<AuditDailyLog> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.AuditDailyLogConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.AuditDailyLogConst.Tag(id) }
                );
            return cacheValue;
           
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
        public override async Task<AuditDailyLog> UpdateAsync(AuditDailyLog entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.AuditDailyLogConst.TagList, UmbrellaCrmConst.AuditDailyLogConst.Tag(entity.Id)]);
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
        public override async Task UpdateManyAsync(IEnumerable<AuditDailyLog> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {

            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.AuditDailyLogConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.AuditDailyLogConst.TagList);
            await _cache.RemoveByTagAsync(updateTasks.ToArray());
        }
        #endregion

        #region 按条件查询用户下面可以访问的信息

        /// <summary>
        /// 按条件查询用户下面可以访问的信息
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页信息</returns>
        public async Task<CrmPagedResult<AuditDailyLog>> GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.AuditDailyLogConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    var total = queryable.Count();

                    var result = await queryable
                        .OrderByIf<AuditDailyLog, IQueryable<AuditDailyLog>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<AuditDailyLog>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.AuditDailyLogConst.TagList }
                );
            return cacheValue;

        }
        #endregion

        #endregion
    }
}
