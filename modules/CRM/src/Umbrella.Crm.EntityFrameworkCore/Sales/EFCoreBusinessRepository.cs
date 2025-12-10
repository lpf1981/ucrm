using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Cache;
using Umbrella.Crm.EntityFrameworkCore;
using Umbrella.Crm.Enums;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 商机仓储
    /// </summary>
    public class EFCoreBusinessRepository : EfCoreRepository<CrmDbContext, Business, Guid>, IBusinessRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreBusinessRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<Business> InsertAsync(Business entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.BusinessConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<Business> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.BusinessConst.TagList);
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
        public override async Task DeleteAsync(Business entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.BusinessConst.TagList, UmbrellaCrmConst.BusinessConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.BusinessConst.TagList, UmbrellaCrmConst.BusinessConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<Business, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.BusinessConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.BusinessConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<Business, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.BusinessConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.BusinessConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<Business> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.BusinessConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.BusinessConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.BusinessConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.BusinessConst.TagList);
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
        public override async Task<Business> UpdateAsync(Business entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.BusinessConst.TagList, UmbrellaCrmConst.BusinessConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<Business> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.BusinessConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.BusinessConst.TagList);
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
        public override async Task<Business> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.BusinessConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.BusinessConst.Tag(id)]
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
        public override async Task<List<Business>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.BusinessConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.BusinessConst.TagList]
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
        public override async Task<List<Business>> GetListAsync(Expression<Func<Business, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.BusinessConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.BusinessConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 根据状态值获取数量

        /// <summary>
        /// 根据状态值获取数量
        /// </summary>
        /// <param name="statusId">状态</param>
        /// <returns>返回数据</returns>
        public async Task<int> GetCountByStatusAsync(Guid statusId)
        {
            var query = await GetQueryableAsync();
            return query.Where(c => c.StatusId == statusId).Count();
        }
        #endregion

        #region 计算数量

        /// <summary>
        /// 计算数量
        /// </summary>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public async Task<int> GetCountByStatusTypeIdAsync(Guid typeId)
        {
            var query = await GetQueryableAsync();
            return query.Where(c => c.StatusTypeId == typeId).Count();
        }
        #endregion

        #region 获取精简数据

        /// <summary>
        /// 获取精简数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<BusinessSimpleVO>> GetSimpleListAsync(string name, int? dataType, Guid? businessId, Guid userId)
        {
            string cacheKey = UmbrellaCrmConst.BusinessConst.SimpleListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(name, dataType, businessId,userId));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = await GetDbSetAsync();
                    var relationship = (await GetDbContextAsync()).Set<OpportunitiesRelationship>();
                    var query = queryable.Join(relationship, x => x.Id, y => y.DataId, (x, y) => new { bz = x, rs = y })
                        .WhereIf(dataType.HasValue, c => c.rs.DataType == dataType)
                        .WhereIf(!name.IsNullOrWhiteSpace(), c => c.bz.BusinessName.Contains(name))
                        .WhereIf(dataType.HasValue, c => c.rs.UserId == userId)
                        .WhereIf(businessId.HasValue, c => c.bz.Id == businessId);

                    var result = await query.OrderBy(c => c.bz.Id).Select(c => new BusinessSimpleVO { Id = c.bz.Id, Name = c.bz.BusinessName, CustomerId = c.bz.CustomerId }).PageBy(0, 1000)
                    .ToListAsync();

                    return result;
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.BusinessConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="customerId">用户ID</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页数据</returns>
        public async Task<CrmPagedResult<Business>> GetPagedListAsync(string keyword, int? sceneType, Guid? customerId, Guid? userId, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.BusinessConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, sceneType, customerId, userId, skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    queryable = queryable
                        .WhereIf(!keyword.IsNullOrWhiteSpace(), c => c.BusinessName.Contains(keyword))
                        .WhereIf(customerId.HasValue, c => c.CustomerId == customerId);

                    if (sceneType.HasValue)
                    {
                        switch (sceneType)
                        {
                            case (int)SceneTypes.Responsible:
                                queryable = queryable.Where(c => c.OwnerUserId == userId || c.CreatorId == userId);
                                break;
                            case (int)SceneTypes.Involved:
                                var relationship = (await GetDbContextAsync()).Set<OpportunitiesRelationship>();
                                queryable = queryable.Join(relationship, x => x.Id, y => y.DataId, (x, y) => new { bz = x, rs = y })
                                .Where(c => c.rs.Level != (int)LevelEnum.Owner && c.rs.UserId == userId).Select(c => c.bz);
                                break;
                            case (int)SceneTypes.Subordinates:

                                break;
                        }

                    }

                    var total = queryable.Count();
                    var result = await queryable
                        .OrderByIf<Business, IQueryable<Business>>(!sorting.IsNullOrWhiteSpace(), sorting)
                        .PageBy(skipCount, maxResultCount)
                        .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<Business>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.BusinessConst.TagList]
                );
            return cacheValue;

        }
        #endregion

        #endregion
    }
}
