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
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 客户信息仓储
    /// </summary>
    public class EFCoreCommunicationRecordRepository : EfCoreRepository<CrmDbContext, CommunicationRecord, Guid>, ICommunicationRecordRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreCommunicationRecordRepository(IDbContextProvider<CrmDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<CommunicationRecord> InsertAsync(CommunicationRecord entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.CommunicationRecordConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<CommunicationRecord> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaCrmConst.CommunicationRecordConst.TagList);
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
        public override async Task DeleteAsync(CommunicationRecord entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaCrmConst.CommunicationRecordConst.TagList, UmbrellaCrmConst.CommunicationRecordConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.CommunicationRecordConst.TagList, UmbrellaCrmConst.CommunicationRecordConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<CommunicationRecord, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await(await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.CommunicationRecordConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.CommunicationRecordConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<CommunicationRecord, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await(await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 删除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.CommunicationRecordConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.CommunicationRecordConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<CommunicationRecord> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaCrmConst.CommunicationRecordConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.CommunicationRecordConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaCrmConst.CommunicationRecordConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaCrmConst.CommunicationRecordConst.TagList);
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
        public override async Task<CommunicationRecord> UpdateAsync(CommunicationRecord entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result =await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaCrmConst.CommunicationRecordConst.TagList, UmbrellaCrmConst.CommunicationRecordConst.Tag(entity.Id)]);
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
        public override async Task UpdateManyAsync(IEnumerable<CommunicationRecord> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaCrmConst.CommunicationRecordConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaCrmConst.CommunicationRecordConst.TagList);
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
        public override async Task<CommunicationRecord> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.CommunicationRecordConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                 tagSelector: res => new[] { UmbrellaCrmConst.CommunicationRecordConst.Tag(id) }
                );
            return cacheValue;
        }
        #endregion

        #region 获取列表

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<List<CommunicationRecord>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.CommunicationRecordConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.CommunicationRecordConst.TagList }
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
        public override async Task<List<CommunicationRecord>> GetListAsync(Expression<Func<CommunicationRecord, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaCrmConst.CommunicationRecordConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate,includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.CommunicationRecordConst.TagList }
                );
            return cacheValue;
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
        public async Task<CrmPagedResult<CommunicationRecord>> GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = string.Format(UmbrellaCrmConst.CommunicationRecordConst.TagList, SafeCacheKeyGenerator.ToSafeCacheKey(keyword, skipCount,maxResultCount, sorting, includeDetails));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    var total = queryable.Count();

                    var result = await queryable
                        .OrderByIf<CommunicationRecord, IQueryable<CommunicationRecord>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new CrmPagedResult<CommunicationRecord>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaCrmConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaCrmConst.CommunicationRecordConst.TagList }
                );
            return cacheValue;

        }
        #endregion 

        #endregion
    }
}
