using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Umbrella.Cache;
using Umbrella.Crm.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 机会和用户映射关系仓储
    /// </summary>
    public class EFCoreOpportunitiesRelationshipRepository : EfCoreRepository<CrmDbContext, OpportunitiesRelationship, Guid>, IOpportunitiesRelationshipRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreOpportunitiesRelationshipRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<OpportunitiesRelationship> InsertAsync(OpportunitiesRelationship entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<OpportunitiesRelationship> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList);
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
        public override async Task DeleteAsync(OpportunitiesRelationship entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList, UmbrellaCrmConst.OpportunitiesRelationshipConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList, UmbrellaCrmConst.FollowUpRecordConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<OpportunitiesRelationship, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.OpportunitiesRelationshipConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<OpportunitiesRelationship, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.OpportunitiesRelationshipConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<OpportunitiesRelationship> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.OpportunitiesRelationshipConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.OpportunitiesRelationshipConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList);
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
        public override async Task<OpportunitiesRelationship> UpdateAsync(OpportunitiesRelationship entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList, UmbrellaCrmConst.OpportunitiesRelationshipConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<OpportunitiesRelationship> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.OpportunitiesRelationshipConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList);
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
        public override async Task<OpportunitiesRelationship> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.OpportunitiesRelationshipConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.OpportunitiesRelationshipConst.Tag(id)]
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
        public override async Task<List<OpportunitiesRelationship>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.OpportunitiesRelationshipConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList]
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
        public override async Task<List<OpportunitiesRelationship>> GetListAsync(Expression<Func<OpportunitiesRelationship, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.OpportunitiesRelationshipConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList]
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
        public async Task<CrmPagedResult<OpportunitiesRelationship>> GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {

            string cacheKey = UmbrellaCrmConst.OpportunitiesRelationshipConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    var total = queryable.Count();
                    var result = await queryable
                        .OrderByIf<OpportunitiesRelationship, IQueryable<OpportunitiesRelationship>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<OpportunitiesRelationship>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 获取用户参与的模块数据列表

        /// <summary>
        /// 获取用户参与的模块数据列表
        /// </summary>
        /// <param name="opportunitiesId">关联数据ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="opportunitiesType">类型</param>
        /// <returns>返回符合条件数据</returns>
        public async Task<OpportunitiesRelationship> GetAsync(Guid opportunitiesId, Guid? userId, int? opportunitiesType)
        {
            string cacheKey = UmbrellaCrmConst.OpportunitiesRelationshipConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(opportunitiesId, userId, opportunitiesType));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();

                    return query.Where(c => c.DataId == opportunitiesId)
                                .WhereIf(userId.HasValue, c => c.UserId == userId)
                                .WhereIf(opportunitiesType.HasValue, c => c.DataType == opportunitiesType).FirstOrDefault();
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.OpportunitiesRelationshipConst.Tag(res.Id)]
                );
            return cacheValue;

        }
        #endregion

        #region 获取用户参与的模块数据列表

        /// <summary>
        /// 获取用户参与的模块数据列表
        /// </summary>
        /// <param name="opportunitiesType">类型</param>
        /// <param name="opportunitiesId">关联数据ID</param>
        /// <param name="level">等级</param>
        /// <returns>返回符合条件数据</returns>
        public async Task<List<OpportunitiesRelationship>> GetListAsync(int opportunitiesType, Guid? opportunitiesId, int? level, Guid? userId)
        {
            string cacheKey = UmbrellaCrmConst.OpportunitiesRelationshipConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(opportunitiesType, opportunitiesId, level, userId));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();

                    return query.Where(c => c.DataType == opportunitiesType)
                        .WhereIf(opportunitiesId.HasValue, c => c.DataId == opportunitiesId)
                        .WhereIf(level.HasValue, c => c.Level == level)
                         .WhereIf(userId.HasValue, c => c.UserId == userId)
                        .ToList();
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList]
                );
            return cacheValue;

        }
        #endregion

        #region 根据ID获取列表

        /// <summary>
        /// 根据ID获取列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<OpportunitiesRelationship>> GetListAsync(List<Guid> ids)
        {
            string cacheKey = UmbrellaCrmConst.OpportunitiesRelationshipConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(ids));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();

                    return query.Where(c => ids.Contains(c.Id)).ToList();
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList]
                );
            return cacheValue;
           
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="opportunitiesTypeType"></param>
        /// <param name="opportunitiesTypeId"></param>
        /// <returns></returns>
        public async Task DeleteAsync(int opportunitiesTypeType, Guid opportunitiesTypeId)
        {
            var ids = (await GetQueryableAsync()).Where(c => c.DataType == opportunitiesTypeType && c.DataId == opportunitiesTypeId).Select(c => c.Id).ToList();
            await DeleteAsync(c => c.DataType == opportunitiesTypeType && c.DataId == opportunitiesTypeId);

            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.OpportunitiesRelationshipConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.OpportunitiesRelationshipConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #endregion
    }
}
