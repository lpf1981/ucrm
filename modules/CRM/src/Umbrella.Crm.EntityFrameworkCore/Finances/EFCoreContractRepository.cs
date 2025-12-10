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
using Umbrella.Crm.Enums;
using Umbrella.Crm.Sales;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 合同仓储接口
    /// </summary>
    public class EFCoreContractRepository : EfCoreRepository<CrmDbContext, Contract, Guid>, IContractRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreContractRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<Contract> InsertAsync(Contract entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.ContractConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<Contract> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.ContractConst.TagList);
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
        public override async Task DeleteAsync(Contract entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ContractConst.TagList, UmbrellaCrmConst.ContractConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ContractConst.TagList, UmbrellaCrmConst.ContractConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<Contract, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ContractConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ContractConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<Contract, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ContractConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ContractConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<Contract> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ContractConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ContractConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ContractConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ContractConst.TagList);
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
        public override async Task<Contract> UpdateAsync(Contract entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ContractConst.TagList, UmbrellaCrmConst.ContractConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<Contract> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.ContractConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.ContractConst.TagList);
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
        public override async Task<Contract> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ContractConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ContractConst.Tag(id) }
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
        public override async Task<List<Contract>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ContractConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                 tagSelector: res => new[] { UmbrellaCrmConst.ContractConst.TagList }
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
        public override async Task<List<Contract>> GetListAsync(Expression<Func<Contract, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ContractConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ContractConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 是否存在指定合同

        /// <summary>
        /// 是否存在指定合同
        /// </summary>
        /// <param name="contractSN">合同编号</param>
        /// <returns>存在返回True, 否则False</returns>
        public async Task<bool> IsExist(string contractSN)
        {
            var query = await GetQueryableAsync();
            query = query.Where(c => c.ContractNumber == contractSN)
                .Where(c => c.State != (int)CrmStatusTypes.AuditRejected || c.State != (int)CrmStatusTypes.Invalid);
            return await query.AnyAsync();
        }
        #endregion

        #region 是否存在指定合同
        public async Task<bool> IsExist(Guid businessId)
        {
            var quyer = await GetQueryableAsync();
            var business = (await GetDbContextAsync()).Set<Business>();

            return quyer.Join(business, x => x.BusinessId, y => y.Id, (x, y) => new { con = x, bus = y }).Where(c => c.bus.Id == businessId).Any();
        }
        #endregion

        #region 作废指定合同

        /// <summary>
        /// 作废指定合同
        /// </summary>
        /// <param name="contractId">合同编号</param>
        /// <param name="remarks">结果</param>
        /// <param name="isEffective">是否生效</param>
        /// <returns>操作成功返回True,否则False</returns>
        public async Task<bool> AuditContract(Guid contractId, string remarks, bool isEffective)
        {
            var contract = await GetAsync(contractId);
            if (contract != null)
            {
                int state = isEffective ? (int)CrmStatusTypes.Audited : (int)CrmStatusTypes.AuditRejected;
                contract.State = state;
                await UpdateAsync(contract);
                return true;
            }

            return false;
        }
        #endregion

        #region 按条件获取数据列表

        /// <summary>
        /// 按条件获取数据列表
        /// </summary>
        /// <param name="keyword">查询关键字</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回数据列表</returns>
        public async Task<List<Contract>> GetAllList(string? keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ContractConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, skipCount, maxResultCount, sorting,includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();
                    query = query.WhereIf(!keyword.IsNullOrWhiteSpace(), op => op.ContractNumber.Contains(keyword) || op.ContractName.Contains(keyword));
                    query = query.Where(c => c.State == (int)CrmStatusTypes.Normal);
                    var list = await query.OrderBy(c => c.CreationTime).Skip(skipCount).Take(maxResultCount).ToListAsync(GetCancellationToken(cancellationToken));

                    return list;
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                 tagSelector: res => new[] { UmbrellaCrmConst.ContractConst.TagList }
                );
            return cacheValue;

        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="contractNumber">编号</param>
        /// <param name="minAmount">最小金额</param>
        /// <param name="maxAmount">最大金额</param>
        /// <param name="customerId">合同客户ID</param>
        /// <param name="customerName">合同处理人</param>
        /// <param name="businessId">关联机会</param>
        /// <param name="contractType">合同类型</param>
        /// <param name="state">状态</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页数据</returns>
        public async Task<CrmPagedResult<Contract>> GetPagedListAsync(string? keyword, string? contractNumber, int? minAmount, int? maxAmount, Guid? customerId, string? customerName, Guid? businessId, int? contractType, int? state, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ContractConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, contractNumber, minAmount, maxAmount, customerId, customerName, businessId, contractType, state,skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();
                    var list = queryable.ToList();
                    queryable = queryable
                        .WhereIf(!keyword.IsNullOrWhiteSpace(), c => c.ContractNumber.Contains(keyword) || c.ContractName.Contains(keyword))
                        .WhereIf(!contractNumber.IsNullOrWhiteSpace(), c => c.ContractNumber == contractNumber)
                        .WhereIf(minAmount.HasValue, c => c.Amount >= minAmount)
                        .WhereIf(maxAmount.HasValue, c => c.Amount < maxAmount)
                        .WhereIf(customerId.HasValue, c => c.CustomerId == customerId)
                        .WhereIf(businessId.HasValue, c => c.BusinessId == businessId)
                        .WhereIf(!customerName.IsNullOrWhiteSpace(), c => c.CustomerName == customerName)
                        .WhereIf(contractType.HasValue, c => c.ContractType == contractType)
                        .WhereIf(state.HasValue, c => c.State == state);

                    var total = queryable.Count();

                    var result = await queryable
                        .OrderByIf<Contract, IQueryable<Contract>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<Contract>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ContractConst.TagList }
                );
            return cacheValue;

        }
        #endregion

        #region 获取审核数量

        /// <summary>
        /// 获取审核数量
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回数量</returns>
        public async Task<int> GetAuditContractCount(Guid userId)
        {
            var query = (await GetQueryableAsync()).Join((await GetDbContextAsync()).Set<OpportunitiesRelationship>(), x => x.Id, y => y.DataId, (x, y) => new { con = x, rl = y });

            query.Where(c => c.rl.UserId == userId);
            return query.Count();
        }
        #endregion

        #region 获取数量

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="day">天数</param>
        /// <returns>返回统计数量</returns>
        public async Task<int> GetCountByRemind(Guid userId, int day)
        {
            var query = (await GetQueryableAsync()).Join((await GetDbContextAsync()).Set<OpportunitiesRelationship>(), x => x.Id, y => y.DataId, (x, y) => new { con = x, rl = y });

            var date = DateTime.Now;
            query.Where(c => c.rl.UserId == userId && c.con.State == (int)AuditedStatusTypes.Audited && c.con.ExpirationDate >= date && c.con.ExpirationDate <= date.AddDays(day));

            return query.Count();
        }
        #endregion

        #region 获取用户的合同

        public async Task<List<Contract>> GetByCustomerAsync(Guid customerId)
        {
            var query = await GetQueryableAsync();
            return query.Where(c => c.CustomerId == customerId).ToList();
        }
        #endregion

        #endregion
    }
}
