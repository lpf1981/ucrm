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
using Umbrella.Crm.Enums;
using Umbrella.Crm.Sales;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 合同回款计划仓储
    /// </summary>
    public class EFCoreReceiptsPlansRepository : EfCoreRepository<CrmDbContext, ReceiptsPlans, Guid>, IReceiptsPlansRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreReceiptsPlansRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<ReceiptsPlans> InsertAsync(ReceiptsPlans entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.ReceiptsPlansConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<ReceiptsPlans> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.ReceiptsPlansConst.TagList);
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
        public override async Task DeleteAsync(ReceiptsPlans entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ReceiptsPlansConst.TagList, UmbrellaCrmConst.ReceiptsPlansConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ReceiptsPlansConst.TagList, UmbrellaCrmConst.ReceiptsPlansConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<ReceiptsPlans, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ReceiptsPlansConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ReceiptsPlansConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<ReceiptsPlans, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ReceiptsPlansConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ReceiptsPlansConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<ReceiptsPlans> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ReceiptsPlansConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ReceiptsPlansConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ReceiptsPlansConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ReceiptsPlansConst.TagList);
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
        public override async Task<ReceiptsPlans> UpdateAsync(ReceiptsPlans entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ReceiptsPlansConst.TagList, UmbrellaCrmConst.ReceiptsPlansConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<ReceiptsPlans> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.ReceiptsPlansConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.ReceiptsPlansConst.TagList);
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
        public override async Task<ReceiptsPlans> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ReceiptsPlansConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                  tagSelector: res => new[] { UmbrellaCrmConst.ReceiptsPlansConst.Tag(id) }
                );
            return cacheValue;
        }
        #endregion

        #region 

        public async Task<ReceiptsPlans> GetByContractAsync(Guid contractId)
        {
            string cacheKey = UmbrellaCrmConst.ReceiptsPlansConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(contractId));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await (await GetQueryableAsync()).Where(c=>c.ContractId == contractId).FirstOrDefaultAsync();
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                  tagSelector: res => new[] { UmbrellaCrmConst.ReceiptsPlansConst.Tag(res.Id) }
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
        public override async Task<List<ReceiptsPlans>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ReceiptsPlansConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                 tagSelector: res => new[] { UmbrellaCrmConst.ReceiptsPlansConst.TagList }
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
        public override async Task<List<ReceiptsPlans>> GetListAsync(Expression<Func<ReceiptsPlans, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ReceiptsPlansConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ReceiptsPlansConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="receivableId">回款编号</param>
        /// <returns>返回计划数据</returns>
        public async Task<ReceiptsPlans> UpdateAsync(Guid id, Guid receivableId)
        {
            // 校验存在
            var plan = await GetAsync(id);
            if (plan == null)
            {
                return null;
            }

            // 更新回款计划
            plan.ReceivableId = receivableId;
            var result = await UpdateAsync(plan);
            return result;
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="contractNo">合同编号</param>
        /// <param name="contractId">合同ID</param>
        /// <param name="remindType">提醒类型</param>
        /// <param name="skipCount">起始位置</param>
        /// <param name="maxResultCount">数据大小</param>
        /// <param name="sorting">排序</param>
        /// <param name="includeDetails">加载详情</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页数据</returns>
        public async Task<CrmPagedResult<ReceiptsPlans>> GetPagedListAsync(Guid? customerId, string? contractNo, Guid? contractId, int? remindType, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ReceiptsPlansConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(customerId, contractNo, contractId, remindType, skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();
                    var contract = (await GetDbContextAsync()).Set<Contract>();
                    queryable = queryable
                        .WhereIf(customerId.HasValue, c => c.CustomerId == customerId)
                        .WhereIf(contractId.HasValue, c => c.ContractId >= contractId);
                    if (!string.IsNullOrEmpty(contractNo))
                    {
                        queryable = queryable.Join(contract, x => x.ContractId, y => y.Id, (x, y) => new { p = x, j = y }).Where(c => c.j.ContractNumber == contractNo).Select(c => c.p);
                    }

                    // Backlog: 回款提醒类型
                    if (remindType == (int)ReminderTypes.Remind_type_needed)
                    {
                        // 待回款
                        queryable = queryable.Where(c => c.ReceivableId == null && c.ReturnTime < DateTime.Now && c.RemindTime < DateTime.Now);
                    }
                    else if (remindType == (int)ReminderTypes.Remind_type_expired)
                    {
                        // 已逾期
                        queryable = queryable.Where(c => c.ReceivableId == null && c.ReturnTime >= DateTime.Now);
                    }
                    else if (remindType == (int)ReminderTypes.Remind_type_received)
                    { // 已回款
                        queryable = queryable.Where(c => c.ReceivableId == null);
                    }

                    var total = queryable.Count();

                    var result = await queryable
                        .OrderByIf<ReceiptsPlans, IQueryable<ReceiptsPlans>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<ReceiptsPlans>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ReceiptsPlansConst.TagList }
                );
            return cacheValue;

        }
        #endregion

        #region 统计数量

        /// <summary>
        /// 统计数量
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <returns>数量</returns>
        public async Task<int> GetReceivablePlanCountByRemind(Guid userId)
        {
            var queryable = await GetQueryableAsync();
            var opportunitiesQuery = (await GetDbContextAsync()).Set<OpportunitiesRelationship>();

            // 我负责的 + 非公海
            return await queryable.Join(opportunitiesQuery, x => x.Id, y => y.UserId, (x, y) => new { customer = x, opportunities = y })
                .Where(c => c.customer.OwnerUserId == userId && c.opportunities.DataType == (int)DataTypes.CRM_RECEIVABLE_PLAN).CountAsync();
        }
        #endregion

        #endregion
    }
}
