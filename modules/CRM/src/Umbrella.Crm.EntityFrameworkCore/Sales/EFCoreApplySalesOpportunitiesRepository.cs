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
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会申请仓储
    /// </summary>
    public class EFCoreApplySalesOpportunitiesRepository : EfCoreRepository<CrmDbContext, ApplySalesOpportunities, Guid>, IApplySalesOpportunitiesRepository
    {

        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreApplySalesOpportunitiesRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<ApplySalesOpportunities> InsertAsync(ApplySalesOpportunities entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList);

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
        public override async Task InsertManyAsync(IEnumerable<ApplySalesOpportunities> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList);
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
        public override async Task DeleteAsync(ApplySalesOpportunities entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList, UmbrellaCrmConst.ApplySalesOpportunitiesConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList, UmbrellaCrmConst.ApplySalesOpportunitiesConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<ApplySalesOpportunities, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ApplySalesOpportunitiesConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<ApplySalesOpportunities, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ApplySalesOpportunitiesConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<ApplySalesOpportunities> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ApplySalesOpportunitiesConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ApplySalesOpportunitiesConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList);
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
        public override async Task<ApplySalesOpportunities> UpdateAsync(ApplySalesOpportunities entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList, UmbrellaCrmConst.ApplySalesOpportunitiesConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<ApplySalesOpportunities> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.ApplySalesOpportunitiesConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList);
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
        public override async Task<ApplySalesOpportunities> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ApplySalesOpportunitiesConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.ApplySalesOpportunitiesConst.Tag(id)]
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
        public override async Task<List<ApplySalesOpportunities>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ApplySalesOpportunitiesConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList]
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
        public override async Task<List<ApplySalesOpportunities>> GetListAsync(Expression<Func<ApplySalesOpportunities, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ApplySalesOpportunitiesConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="opportunityId">机会ID</param>
        /// <param name="state">状态</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页数据</returns>
        public async Task<CrmPagedResult<ApplySalesOpportunities>> GetPagedListAsync(Guid? opportunityId, int? state, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ApplySalesOpportunitiesConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(opportunityId, state, skipCount, maxResultCount, sorting, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    queryable = queryable
                        .WhereIf(opportunityId.HasValue, c => c.OpportunitiesId == opportunityId.Value)
                        .WhereIf(state.HasValue, c => c.State == state.Value);

                    var total = queryable.Count();
                    var result = await queryable
                        .OrderByIf<ApplySalesOpportunities, IQueryable<ApplySalesOpportunities>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<ApplySalesOpportunities>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 根据申请人ID获取申请信息

        /// <summary>
        /// 根据申请人ID获取申请信息
        /// </summary>
        /// <param name="opportunityId">机会ID</param>
        /// <param name="applyerID">申请人ID</param>
        /// <returns>申请机会</returns>
        public async Task<ApplySalesOpportunities> GetOpportunityByUser(Guid opportunityId, Guid applyerID)
        {
            string cacheKey = UmbrellaCrmConst.ApplySalesOpportunitiesConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(opportunityId, applyerID));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    int state = (int)CrmStatusTypes.Invalid;

                    var data = await (await GetQueryableAsync())
                        .Where(c => c.OpportunitiesId == opportunityId)
                        .Where(c => c.ApplyerID == applyerID)
                        .Where(c => c.State != state).OrderBy(c => c.CreationTime).FirstOrDefaultAsync();

                    return data;
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.ApplySalesOpportunitiesConst.Tag(res.Id)]
                );
            return cacheValue;
        }
        #endregion

        #region 获取指定机会关联的全部数据

        /// <summary>
        /// 获取指定机会关联的全部数据
        /// </summary>
        /// <param name="opportunityId">机会ID</param>
        /// <returns>返回数据列表</returns>
        public async Task<List<ApplySalesOpportunities>> GetByOpportunitiesId(Guid opportunityId, CrmStatusTypes? status)
        {
            string cacheKey = UmbrellaCrmConst.ApplySalesOpportunitiesConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(opportunityId, status));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();

                    return query.Where(c => c.OpportunitiesId == opportunityId)
                           .WhereIf(status.HasValue, c => c.State == (int)status).ToList();
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.ApplySalesOpportunitiesConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        //#region 拒绝

        ///// <summary>
        ///// 拒绝
        ///// </summary>
        ///// <param name="opportunitiyId">操作记录ID</param>
        ///// <param name="remarks">备注</param>
        ///// <returns>操作成功返回true,否则false</returns>
        //public async Task<bool> RefuseAssign(Guid opportunitiyId,Guid applyerId, string remarks)
        //{
        //    var dbContext = (await GetDbContextAsync()).Set<SalesOpportunities>();
        //    var request = await GetQueryableAsync();
        //    var model = await dbContext.Where(c => c.Id == opportunitiyId).FirstOrDefaultAsync();
        //    if (model == null)
        //    {
        //        return false;
        //    }

        //    var restate = request.Any(c => c.OpportunitiesId == opportunitiyId && c.State == (int)CrmStatusTypes.TobeAssign);
        //    model.State = restate ? (int)CrmStatusTypes.TobeAssign : (int)CrmStatusTypes.Newly;
        //    dbContext.Update(model);
        //    var apply = request.Where(c => c.OpportunitiesId == opportunitiyId && c.ApplyerID == applyerId).FirstOrDefault();
        //    if (apply == null)
        //    {
        //        return false;
        //    }

        //    apply.State = (int)CrmStatusTypes.Invalid;
        //    apply.ProcessingTime = DateTime.Now;
        //    apply.ProcessResult = "Invalid";
        //    await base.UpdateAsync(apply);

        //    return true;
        //}
        //#endregion

        #endregion
    }
}
