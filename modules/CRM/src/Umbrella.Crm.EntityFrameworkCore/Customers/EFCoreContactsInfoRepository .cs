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
using Umbrella.Tools;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 客户信息仓储
    /// </summary>
    public class EFCoreContactsInfoRepository : EfCoreRepository<CrmDbContext, ContactsInfo, Guid>, IContactsInfoRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreContactsInfoRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<ContactsInfo> InsertAsync(ContactsInfo entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.ContactsInfoConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<ContactsInfo> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.ContactsInfoConst.TagList);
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
        public override async Task DeleteAsync(ContactsInfo entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ContactsInfoConst.TagList, UmbrellaCrmConst.ContactsInfoConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ContactsInfoConst.TagList, UmbrellaCrmConst.ContactsInfoConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<ContactsInfo, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await(await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ContactsInfoConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ContactsInfoConst.TagList);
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
        public override  async Task DeleteDirectAsync(Expression<Func<ContactsInfo, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await(await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ContactsInfoConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ContactsInfoConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<ContactsInfo> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ContactsInfoConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ContactsInfoConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.ContactsInfoConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.ContactsInfoConst.TagList);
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
        public override async Task<ContactsInfo> UpdateAsync(ContactsInfo entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.ContactsInfoConst.TagList, UmbrellaCrmConst.ContactsInfoConst.Tag(entity.Id)]);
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
        public override async Task UpdateManyAsync(IEnumerable<ContactsInfo> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.ContactsInfoConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.ContactsInfoConst.TagList);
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
        public override async Task<ContactsInfo> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ContactsInfoConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ContactsInfoConst.Tag(id) }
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
        public override async Task<List<ContactsInfo>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ContactsInfoConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                 tagSelector: res => new[] { UmbrellaCrmConst.ContactsInfoConst.TagList }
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
        public override async Task<List<ContactsInfo>> GetListAsync(Expression<Func<ContactsInfo, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ContactsInfoConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                 tagSelector: res => new[] { UmbrellaCrmConst.ContactsInfoConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 按条件查询用户下面可以访问的信息

        /// <summary>
        /// 按条件查询用户下面可以访问的信息
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="phoneNumber">电话</param>
        /// <param name="customerId">用户ID</param>
        /// <param name="mobile">手机</param>
        /// <param name="email">邮箱</param>
        /// <param name="qq">qq</param>
        /// <param name="wechat">微信</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页信息</returns>
        public async Task<CrmPagedResult<ContactsInfo>> GetPagedListAsync(string keyword, string phoneNumber, Guid? customerId, string mobile, string email, string qq, string wechat, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.ContactsInfoConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, phoneNumber, customerId, mobile, email, qq, wechat, skipCount, maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    queryable = queryable
                                .WhereIf(!string.IsNullOrEmpty(keyword), t => t.ContactName.Contains(keyword) || t.Email == keyword)
                                .WhereIf(!phoneNumber.IsNullOrEmpty(), t => t.Telephone == phoneNumber)
                                .WhereIf(customerId.HasValue, c => c.CustomerId == customerId)
                                .WhereIf(!string.IsNullOrEmpty(mobile), c => c.MobilePhone == mobile)
                                .WhereIf(!string.IsNullOrEmpty(email), c => c.Email == email)
                                .WhereIf(!string.IsNullOrEmpty(qq), c => c.QQ == qq)
                                .WhereIf(!string.IsNullOrEmpty(wechat), t => t.WeChat == wechat)
                                .WhereIf(!phoneNumber.IsNullOrEmpty(), t => t.Telephone.Contains(phoneNumber) || t.MobilePhone.Contains(phoneNumber));
                    var total = queryable.Count();

                    var result = await queryable
                        .OrderByIf<ContactsInfo, IQueryable<ContactsInfo>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<ContactsInfo>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ContactsInfoConst.TagList }
                );
            return cacheValue;

        }

        #endregion

        #region 数据是否存在

        /// <summary>
        /// 数据是否存在
        /// </summary>
        /// <param name="customerName">用户名</param>
        /// <param name="mobilePhone">电话</param>
        /// <returns>存在返回True,否则False</returns>
        public async Task<bool> IsExist(string customerName, string mobilePhone)
        {
            return await (await GetDbSetAsync()).AnyAsync(c => c.ContactName == customerName && c.MobilePhone == mobilePhone);
        }
        #endregion

        #region 根据ID列表获取数据

        /// <summary>
        /// 根据ID列表获取数据
        /// </summary>
        /// <param name="ids">ID列表</param>
        /// <returns>返回列表</returns>
        public async Task<List<ContactsInfo>> GetListAsync(List<Guid> ids)
        {
            string cacheKey = UmbrellaCrmConst.ContactsInfoConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(ids));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var list = await (await GetQueryableAsync()).Where(c => ids.Contains(c.Id)).ToListAsync();
                    return list;
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.ContactsInfoConst.TagList }
                );
            return cacheValue;


        }
        #endregion

        #region 获取用户下的联系人数量

        /// <summary>
        /// 获取用户下的联系人数量
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        public async Task<int> GetCountAsync(Guid customerId)
        {
            var count = await (await GetQueryableAsync()).CountAsync(c => c.CustomerId == customerId);
            return count;
        }
        #endregion

        #endregion
    }
}
