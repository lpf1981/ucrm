using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Umbrella.Cache;
using Umbrella.Crm.Configurations;
using Umbrella.Crm.EntityFrameworkCore;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Sales;
using Umbrella.Crm.Settings;
using Umbrella.Tools;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Settings;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 客户信息仓储
    /// </summary>
    public class EFCoreCustomerInfoRepository : EfCoreRepository<CrmDbContext, CustomerInfo, Guid>, ICustomerInfoRepository
    {
        #region Fields
        private readonly ISettingProvider _settingProvider;
        private readonly IAbpMultiRedisCache _cache;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreCustomerInfoRepository(ISettingProvider settingProvider, IAbpMultiRedisCacheFactory factory, IDbContextProvider<CrmDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
            _settingProvider = settingProvider;
            _cache = factory.Create(UmbrellaCrmConst.CacheKey);
        }
        #endregion

        #region Methods

        #region 创建客户信息

        /// <summary>
        /// 创建客户信息
        /// </summary>
        /// <param name="entity">要添加的客户信息</param>
        /// <param name="autoSave">保存</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回添加后的数据</returns>
        public override async Task<CustomerInfo> InsertAsync(CustomerInfo entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            bool _exist = await IsExist(entity.CustomerName, entity.Mobile);
            if (_exist)
            {
                throw new Exception(string.Empty);
            }

            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.CustomerInfoConst.TagList);
            return result;
        }
        #endregion

        public override async Task InsertManyAsync(IEnumerable<CustomerInfo> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.CustomerInfoConst.TagList);
        }

        public override async Task DeleteAsync(CustomerInfo entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.CustomerInfoConst.TagList, UmbrellaCrmConst.CustomerInfoConst.Tag(entity.Id)]);
        }

        public override async Task DeleteAsync(Guid id, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(id, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.CustomerInfoConst.TagList, UmbrellaCrmConst.CustomerInfoConst.Tag(id)]);
        }

        public override async Task DeleteAsync(Expression<Func<CustomerInfo, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.CustomerInfoConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.CustomerInfoConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }

        public override async Task DeleteDirectAsync(Expression<Func<CustomerInfo, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.CustomerInfoConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.CustomerInfoConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }

        public override async Task DeleteManyAsync(IEnumerable<CustomerInfo> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.CustomerInfoConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.CustomerInfoConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }

        public override async Task DeleteManyAsync(IEnumerable<Guid> ids, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteManyAsync(ids, autoSave, cancellationToken);

            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.CustomerInfoConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.CustomerInfoConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }

        public override async Task<CustomerInfo> UpdateAsync(CustomerInfo entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.CustomerInfoConst.TagList, UmbrellaCrmConst.CustomerInfoConst.Tag(entity.Id)]);
            return result;
        }

        public override async Task UpdateManyAsync(IEnumerable<CustomerInfo> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.CustomerInfoConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.CustomerInfoConst.TagList);
            await _cache.RemoveByTagAsync(updateTasks.ToArray());
        }

        public override async Task<CustomerInfo> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.CustomerInfoConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.CustomerInfoConst.Tag(id) }
                );
            return cacheValue;
        }

        public override async Task<List<CustomerInfo>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.CustomerInfoConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.CustomerInfoConst.TagList }
                );
            return cacheValue;
        }

        public override async Task<List<CustomerInfo>> GetListAsync(Expression<Func<CustomerInfo, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.CustomerInfoConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.CustomerInfoConst.TagList }
                );
            return cacheValue;
        }
        #region 按条件查询用户下面可以访问的信息

        /// <summary>
        /// 按条件查询用户下面可以访问的信息
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="customerId">用户ID</param>
        /// <param name="minCreditRating">最低信用评级</param>
        /// <param name="maxCreditRating">最高信用评级</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页信息</returns>
        public async Task<CrmPagedResult<CustomerInfo>> GetPagedListAsync(string keyword, Guid? customerId, int? minCreditRating, int? maxCreditRating, int? sceneType, Guid? userId, string? mobile, int? industryId, int? level, int? source,List<Guid>? ids, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.CustomerInfoConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, customerId, minCreditRating, maxCreditRating, sceneType, userId, mobile, industryId, level, source, ids, skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    queryable = queryable.WhereIf(customerId.HasValue, c => c.CreatorId == customerId || c.ShareBy == customerId || c.IsPublic)
                                .WhereIf(!keyword.IsNullOrEmpty(), t => t.CustomerName.Contains(keyword) || t.CustomerSN.Contains(keyword))
                                .WhereIf(!mobile.IsNullOrEmpty(), t => t.Telephone.Contains(mobile) || t.Mobile.Contains(mobile))
                                .WhereIf(sceneType == 1 && userId.HasValue, t => t.OwnerUserId == userId)
                                .WhereIf(industryId.HasValue, t => t.Industry == industryId)
                                .WhereIf(level.HasValue, t => t.Grade == level)
                                .WhereIf(source.HasValue, t => t.Source == source)
                                .WhereIf(minCreditRating.HasValue, t => t.CreditRating > minCreditRating.Value)
                                .WhereIf(maxCreditRating.HasValue, t => t.CreditRating <= maxCreditRating.Value);
                    if (sceneType.HasValue && sceneType == 2)
                    {
                        var opportunitiesQuery = (await GetDbContextAsync()).Set<OpportunitiesRelationship>();
                        queryable = queryable.Join(opportunitiesQuery, x => x.Id, y => y.DataId, (x, y) => new { qt = x, op = y }).Where(c => c.op.DataType == (int)DataTypes.CRM_CUSTOMER && c.op.Level == (int)LevelEnum.Read).Select(c => c.qt);
                    }
                    if (sceneType.HasValue && sceneType == 3 && userId.HasValue)
                    {
                        queryable = queryable.Where(c => ids.Contains(c.OwnerUserId.Value));
                    }
                    var total = queryable.Count();

                    var result = await queryable
                        .OrderByIf<CustomerInfo, IQueryable<CustomerInfo>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<CustomerInfo>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.CustomerInfoConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 是否存在

        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="customerName">客户名</param>
        /// <param name="mobilePhone">用户电话</param>
        /// <returns>存在返回-true，否则-false</returns>
        public async Task<bool> IsExist(string customerName, string mobilePhone)
        {
            var query = await GetQueryableAsync();
            if (string.IsNullOrEmpty(customerName) && string.IsNullOrEmpty(mobilePhone))
            {
                throw new ArgumentNullException(string.Empty);
            }

            query = query.Where(c => c.CustomerName == customerName || c.Mobile == mobilePhone).Where(c => c.State != (int)CrmStatusTypes.Invalid);
            return await query.AnyAsync();
        }
        #endregion

        #region 转移客户

        /// <summary>
        /// 转移客户
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <param name="userId">用户ID</param>
        /// <returns>无返回值</returns>
        public async Task TransferCustomer(List<CustomerInfo> customer, Guid userId)
        {
            var ids = customer.Select(c => c.Id).ToArray();
            var query = await GetQueryableAsync();
            var list = query.Where(c => ids.Contains(c.Id)).ToList();
            foreach (var m in list)
            {
                m.ShareBy = userId;
            }

            await UpdateManyAsync(list);
        }

        #endregion

        #region 进入公海客户提醒的客户列表

        /// <summary>
        /// 进入公海客户提醒的客户列表
        /// </summary>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页信息</returns>
        public async Task<CrmPagedResult<CustomerInfo>> GetPutPoolRemindCustomerPage(int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            
            string cacheKey = UmbrellaCrmConst.CustomerInfoConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    var opportunitiesQuery = (await GetDbContextAsync()).Set<SalesOpportunities>();

                    queryable = queryable.Join(opportunitiesQuery, x => x.Id, y => y.CustomerId, (x, y) => new { customer = x, opportunities = y }).Select(c => c.customer);

                    var total = queryable.Count();

                    var result = await queryable
                        .OrderByIf<CustomerInfo, IQueryable<CustomerInfo>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<CustomerInfo>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.CustomerInfoConst.TagList }
                );
            return cacheValue;

        }
        #endregion

        #region 进入公海客户的数量

        /// <summary>
        /// 进入公海客户的数量
        /// </summary>
        /// <returns>返回数量</returns>
        public async Task<int> PutPoolRemindCustomerCount()
        {
            var queryable = await GetQueryableAsync();

            var opportunitiesQuery = (await GetDbContextAsync()).Set<SalesOpportunities>();

            return await queryable.Join(opportunitiesQuery, x => x.Id, y => y.CustomerId, (x, y) => new { customer = x, opportunities = y }).CountAsync();
        }
        #endregion

        #region 获得今日需联系客户数量

        /// <summary>
        /// 获得今日需联系客户数量
        /// </summary>
        /// <param name="ownerId">用户ID</param>
        /// <returns>返回数量</returns>
        public async Task<int> TodayContactCount(Guid ownerId)
        {
            // 我负责的 + 非公海
            var queryable = await GetQueryableAsync();

            queryable = queryable.Where(c => c.OwnerUserId == ownerId || (c.OwnerUserId == null && c.IsPublic));

            // 今天需联系
            var today = DateTime.Now;
            var beginOfToday = DateTimeHelper.BeginOfDay(today);
            var endOfToday = DateTimeHelper.EndOfDay(today);
            queryable = queryable.Where(c => c.ContactNextTime > beginOfToday && c.ContactNextTime <= endOfToday);
            return queryable.Count();
        }
        #endregion

        #region 判断插入数据量是否超出了限制

        /// <summary>
        /// 判断插入数据量是否超出了限制
        /// </summary>
        /// <param name="tenantId">租户ID</param>
        /// <param name="newCount">要插入的数量</param>
        /// <returns>允许插入返回：true，否则：false</returns>
        public async Task<bool> ValidateCustomerExceedOwnerLimit(Guid tenantId, int newCount)
        {
            var config = await _settingProvider.GetOrNullAsync(CustomerSettingNames.NumberOfCustomers);

            if (int.TryParse(config, out int num))
            {
                var queryable = await GetQueryableAsync();

                var dealOwnerCount = await queryable.Where(c => c.TenantId == tenantId).CountAsync();
                if ((dealOwnerCount + newCount) <= num)
                {
                    return true;
                }
            }

            return false;
        }

        #endregion

        #region 获得分配给我的客户数量

        /// <summary>
        /// 获得分配给我的客户数量
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<int> GetCountByFollow(Guid userId)
        {
            var queryable = await GetQueryableAsync();
            var opportunitiesQuery = (await GetDbContextAsync()).Set<OpportunitiesRelationship>();

            // 我负责的 + 非公海
            return await queryable.Join(opportunitiesQuery, x => x.Id, y => y.UserId, (x, y) => new { customer = x, opportunities = y })
                .Where(c => c.customer.UserId == userId && c.opportunities.DataType == (int)DataTypes.CRM_CUSTOMER).CountAsync();
        }
        #endregion

        #endregion
    }
}
