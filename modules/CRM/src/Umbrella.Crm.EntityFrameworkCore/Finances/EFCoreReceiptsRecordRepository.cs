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
    /// 合同回款记录仓储
    /// </summary>
    public class EFCoreReceiptsRecordRepository : EfCoreRepository<CrmDbContext, ReceiptsRecord, Guid>, IReceiptsRecordRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreReceiptsRecordRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<ReceiptsRecord> InsertAsync(ReceiptsRecord entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.ReceiptsRecordConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<ReceiptsRecord> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.ReceiptsRecordConst.TagList);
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
        public override async Task DeleteAsync(ReceiptsRecord entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ReceiptsRecordConst.TagList, UmbrellaCrmConst.ReceiptsRecordConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ReceiptsRecordConst.TagList, UmbrellaCrmConst.ReceiptsRecordConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<ReceiptsRecord, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ReceiptsRecordConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ReceiptsRecordConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<ReceiptsRecord, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ReceiptsRecordConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ReceiptsRecordConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<ReceiptsRecord> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ReceiptsRecordConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ReceiptsRecordConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ReceiptsRecordConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ReceiptsRecordConst.TagList);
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
        public override async Task<ReceiptsRecord> UpdateAsync(ReceiptsRecord entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ReceiptsRecordConst.TagList, UmbrellaCrmConst.ReceiptsRecordConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<ReceiptsRecord> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.ReceiptsRecordConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.ReceiptsRecordConst.TagList);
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
        public override async Task<ReceiptsRecord> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ReceiptsRecordConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ReceiptsRecordConst.Tag(id) }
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
        public override async Task<List<ReceiptsRecord>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ReceiptsRecordConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ReceiptsRecordConst.TagList }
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
        public override async Task<List<ReceiptsRecord>> GetListAsync(Expression<Func<ReceiptsRecord, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ReceiptsRecordConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ReceiptsRecordConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="contractNumber">合同编码</param>
        /// <param name="customerName">用户名</param>
        /// <param name="contractType">合同类型</param>
        /// <param name="state">状态</param>
        /// <param name="minAmount">最小金额</param>
        /// <param name="maxAmount">最大金额</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页数据</returns>
        public async Task<CrmPagedResult<ReceiptsRecordResponse>> GetPagedListAsync(string? keyword, string contractNumber, string customerName, int? contractType, int? state, int? minAmount, int? maxAmount, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ReceiptsRecordConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, contractNumber, customerName, contractType, state, customerName, minAmount, maxAmount, skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();
                    var contractQuery = (await GetDbContextAsync()).Set<Contract>();
                    var query = queryable.Join(contractQuery, x => x.ContractId, y => y.Id, (x, y) => new { record = x, contract = y })
                        .WhereIf(!keyword.IsNullOrWhiteSpace(), c => c.record.Remarks.Contains(keyword))
                        .WhereIf(!contractNumber.IsNullOrWhiteSpace(), c => c.contract.ContractNumber.Contains(contractNumber))
                        .WhereIf(!customerName.IsNullOrWhiteSpace(), c => c.contract.CustomerName.Contains(customerName))
                        .WhereIf(contractType.HasValue, c => c.contract.ContractType == contractType)
                        .WhereIf(minAmount.HasValue, c => c.record.Amount >= minAmount)
                        .WhereIf(maxAmount.HasValue, c => c.record.Amount < maxAmount)
                        .WhereIf(state.HasValue, c => c.record.State == state);

                    var total = query.Count();

                    var result = await query
                    .PageBy(skipCount, maxResultCount).Select(c => new ReceiptsRecordResponse
                    {
                        CheckState = c.contract.CheckState,
                        ContactAddress = c.contract.ContactAddress,
                        ContactEmail = c.contract.ContactEmail,
                        ContractName = c.contract.ContractName,
                        ContractNumber = c.contract.ContractNumber,
                        ContractType = c.contract.ContractType,
                        CustomerId = c.contract.CustomerId,
                        CustomerName = c.contract.CustomerName,
                        CustomerPhone = c.contract.CustomerPhone,
                        Amount = c.contract.Amount,
                        ExpirationDate = c.contract.ExpirationDate,
                        IsInvoiced = c.contract.IsInvoiced,
                        PaidAmount = c.contract.PaidAmount,
                        PaymentType = c.contract.PaymentType,
                        Remarks = c.contract.Remarks,
                        SignUserId = c.contract.SignUserId,
                        SigningDate = c.contract.SigningDate,
                        SigningStaff = c.contract.SigningStaff,
                        SigningStaffId = c.contract.SigningStaffId,
                        State = c.contract.State,
                        TenantId = c.contract.TenantId,
                    })
                    .OrderByIf<ReceiptsRecordResponse, IQueryable<ReceiptsRecordResponse>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<ReceiptsRecordResponse>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ReceiptsRecordConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 根据编号获取数据

        /// <summary>
        /// 根据编号获取数据
        /// </summary>
        /// <param name="no">编号</param>
        /// <returns>返回数据</returns>
        public async Task<ReceiptsRecord> GetByNoAsync(string no)
        {
            string cacheKey = UmbrellaCrmConst.ReceiptsRecordConst.CacheKeyByCondition(no);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return (await GetQueryableAsync()).Where(c => c.ReceiptsNo == no).FirstOrDefault();
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ReceiptsRecordConst.Tag(res.Id) }
                );
            return cacheValue;

            
        }
        #endregion

        #region 根据合同和状态查询数据

        /// <summary>
        /// 根据合同和状态查询数据
        /// </summary>
        /// <param name="contractId">合同ID</param>
        /// <param name="auditStatus">状态集合</param>
        /// <returns>返回列表</returns>
        public async Task<List<ReceiptsRecord>> GetListByContractIdAsync(Guid contractId, List<int> auditStatus)
        {
            var query = await GetQueryableAsync();
            return await query.Where(c => c.ContractId == contractId && auditStatus.Contains(c.State)).ToListAsync();
        }
        #endregion

        #region 查询关联合同的回款数量

        /// <summary>
        /// 查询关联合同的回款数量
        /// </summary>
        /// <param name="contractId">合同ID</param>
        /// <returns>数量</returns>
        public async Task<int> GetCountByContractAsync(Guid contractId)
        {
            return (await GetQueryableAsync()).Where(c => c.ContractId == contractId).Count();
        }
        #endregion

        #region 获取统计数量

        /// <summary>
        /// 获取统计数量
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>统计数量</returns>
        public async Task<int> GetCountByCustomerAsync(Guid userId)
        {
            var query = await GetQueryableAsync();
            var relation = (await GetDbContextAsync()).Set<OpportunitiesRelationship>();

            return query.Join(relation, x => x.Id, y => y.DataId, (x, y) => new { re = x, rel = y }).Where(c => c.rel.DataType == (int)DataTypes.CRM_RECEIVABLE && c.rel.UserId == userId && c.rel.Level == (int)LevelEnum.Owner).Count();
        }
        #endregion

        #endregion
    }
}
