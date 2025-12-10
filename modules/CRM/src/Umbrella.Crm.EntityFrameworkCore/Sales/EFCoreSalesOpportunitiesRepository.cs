using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Umbrella.Cache;
using Umbrella.Crm.Customers;
using Umbrella.Crm.EntityFrameworkCore;
using Umbrella.Crm.Enums;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会仓储类
    /// </summary>
    public class EFCoreSalesOpportunitiesRepository : EfCoreRepository<CrmDbContext, SalesOpportunities, Guid>, ISalesOpportunitiesRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreSalesOpportunitiesRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<SalesOpportunities> InsertAsync(SalesOpportunities entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.SalesOpportunitiesConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<SalesOpportunities> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.SalesOpportunitiesConst.TagList);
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
        public override async Task DeleteAsync(SalesOpportunities entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.SalesOpportunitiesConst.TagList, UmbrellaCrmConst.SalesOpportunitiesConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.SalesOpportunitiesConst.TagList, UmbrellaCrmConst.SalesOpportunitiesConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<SalesOpportunities, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.SalesOpportunitiesConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.SalesOpportunitiesConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<SalesOpportunities, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.SalesOpportunitiesConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.SalesOpportunitiesConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<SalesOpportunities> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.SalesOpportunitiesConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.SalesOpportunitiesConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.SalesOpportunitiesConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.SalesOpportunitiesConst.TagList);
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
        public override async Task<SalesOpportunities> UpdateAsync(SalesOpportunities entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.SalesOpportunitiesConst.TagList, UmbrellaCrmConst.SalesOpportunitiesConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<SalesOpportunities> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.SalesOpportunitiesConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.SalesOpportunitiesConst.TagList);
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
        public override async Task<SalesOpportunities> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.SalesOpportunitiesConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.SalesOpportunitiesConst.Tag(id)]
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
        public override async Task<List<SalesOpportunities>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.SalesOpportunitiesConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.SalesOpportunitiesConst.TagList]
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
        public override async Task<List<SalesOpportunities>> GetListAsync(Expression<Func<SalesOpportunities, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.SalesOpportunitiesConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.SalesOpportunitiesConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="grade">等级</param>
        /// <param name="stage">阶段</param>
        /// <param name="saleSource">来源</param>
        /// <param name="assignorId">指派人</param>
        /// <param name="state">状态</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页信息</returns>
        public async Task<CrmPagedResult<SalesOpportunities>> GetPagedListAsync(string keyword, int? grade, int? stage, int? saleSource, Guid? assignorId, int? state, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.SalesOpportunitiesConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, grade, stage, saleSource, assignorId, state, skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    queryable = queryable.WhereIf(!keyword.IsNullOrWhiteSpace(), c => c.OpportunitiesName.Contains(keyword) || c.Contacts.Contains(keyword))
                        .WhereIf(grade.HasValue, c => c.Grade == grade.Value)
                        .WhereIf(stage.HasValue, c => c.Stage == stage)
                        .WhereIf(saleSource.HasValue, c => c.SaleSource == saleSource)
                        .WhereIf(assignorId.HasValue && assignorId != Guid.Empty, c => c.OwnerUserId == assignorId.Value)
                        .WhereIf(state.HasValue, c => c.State == state.Value);

                    var total = queryable.Count();
                    var result = await queryable
                        .OrderByIf<SalesOpportunities, IQueryable<SalesOpportunities>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<SalesOpportunities>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.SalesOpportunitiesConst.TagList]
                );
            return cacheValue;

        }
        #endregion

        #region 转入公海

        /// <summary>
        /// 转入公海
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <returns>无返回值</returns>
        public async Task ConvertToPublic(List<CustomerInfo> customer)
        {
            // 循环
            foreach (var m in customer)
            {
                var entity = (await GetQueryableAsync()).Where(c => c.OpportunitiesName == m.CustomerName && c.Telephone == m.Telephone).FirstOrDefault();
                if (entity == null)
                {
                    SalesOpportunities opportunities = new SalesOpportunities
                    {
                        Contacts = m.Contacts,
                        Telephone = m.Telephone,
                        OpportunitiesName = m.CustomerName,
                        Grade = m.Grade,
                        SaleSource = m.Source,
                        CustomerId = m.Id,
                    };
                    await InsertAsync(opportunities);
                }
                else
                {
                    entity.Contacts = m.Contacts;
                    entity.Grade = m.Grade;
                    entity.SaleSource = m.Source;
                    entity.CustomerId = m.Id;
                    await UpdateAsync(entity);
                }
            }
        }
        #endregion

        #region 获取列表

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="opportunitiesIds">机会ID</param>
        /// <returns>返回机会列表</returns>
        public async Task<List<SalesOpportunities>> GetListAsync(List<Guid> opportunitiesIds)
        {
            string cacheKey = UmbrellaCrmConst.SalesOpportunitiesConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(opportunitiesIds));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var request = await GetQueryableAsync();

                    return await request.Where(c => opportunitiesIds.Contains(c.Id)).ToListAsync();
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.SalesOpportunitiesConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 个人指派机会列表

        /// <summary>
        /// 个人指派机会列表
        /// </summary>
        /// <param name="assignorId">接收人ID</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页值</returns>
        public async Task<CrmPagedResult<SalesOpportunities>> AssignOpportunityList(Guid assignorId, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.SalesOpportunitiesConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(assignorId, skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();
                    int state = (int)CrmStatusTypes.Assigned;
                    queryable = queryable.Where(c => c.OwnerUserId == assignorId && c.State == state);

                    int totalCount = queryable.Count();
                    var result = await queryable
                        .OrderByIf<SalesOpportunities, IQueryable<SalesOpportunities>>(!sorting.IsNullOrWhiteSpace(), sorting)
                        .PageBy(skipCount, maxResultCount)
                        .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<SalesOpportunities>(totalCount, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.SalesOpportunitiesConst.TagList]
                );
            return cacheValue;

        }

        #endregion

        #region 机会申请列表

        /// <summary>
        /// 机会申请列表
        /// </summary>
        /// <param name="search">查询条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<CrmPagedResult<SalesOpportunities>> ApplyOpportunityList(string keyword, int? grade, int? stage, int? saleSource, Guid? assignorId, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {

            string cacheKey = UmbrellaCrmConst.SalesOpportunitiesConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, grade, stage, saleSource, assignorId, skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();
                    var dbContext = await GetDbContextAsync();
                    int state = (int)CrmStatusTypes.TobeAssign;

                    // 按照ID查询
                    var saleids = dbContext.Set<ApplySalesOpportunities>().Where(c => c.State == state)
                        .OrderBy(c => c.CreationTime).GroupBy(c => c.OpportunitiesId).Select(c => new { id = c.Key });
                    var ids = saleids.Select(t => t.id).ToList();

                    queryable = queryable.Where(c => ids.Contains(c.Id) && c.State == state);

                    int totalCount = queryable.Count();

                    var result = await queryable
                        .OrderByIf<SalesOpportunities, IQueryable<SalesOpportunities>>(!sorting.IsNullOrWhiteSpace(), sorting)
                        .PageBy(skipCount, maxResultCount)
                        .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<SalesOpportunities>(totalCount, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => [UmbrellaCrmConst.SalesOpportunitiesConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 获得分配给我的、待跟进的线索数量

        /// <summary>
        /// 获得分配给我的、待跟进的线索数量
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回数量</returns>
        public async Task<int> GetCountByFollow(Guid userId)
        {
            var query = await GetQueryableAsync();
            var dbContext = (await GetDbContextAsync()).Set<OpportunitiesRelationship>();
            var count = query.Join(dbContext, x => x.Id, y => y.DataId, (x, y) => new { op = x, or = y })
                .Where(c => c.or.UserId == userId && c.or.DataType == (int)DataTypes.CRM_CLUE && c.op.TransformStatus == false).Count();
            return count;
        }
        #endregion

        #endregion
    }
}
