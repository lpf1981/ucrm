using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Cache;
using Umbrella.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Systems
{
    internal class EFCoreOrganizationPostRepository : EfCoreRepository<UmbrellaDbContext, OrganizationPost, Guid>, IOrganizationPostRepository
    {
        #region Fields
        private readonly IAbpMultiRedisCache _cache;
        #endregion

        #region Constructor

        public EFCoreOrganizationPostRepository(IDbContextProvider<UmbrellaDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
            : base(dbContextProvider)
        {
            _cache = factory.Create(UmbrellaConst.CacheKey);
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
        public override async Task<OrganizationPost> InsertAsync(OrganizationPost entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.OrganizationPostConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<OrganizationPost> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.OrganizationPostConst.TagList);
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
        public override async Task DeleteAsync(OrganizationPost entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaConst.OrganizationPostConst.TagList, UmbrellaConst.OrganizationPostConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaConst.OrganizationPostConst.TagList, UmbrellaConst.OrganizationPostConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<OrganizationPost, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.OrganizationPostConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.OrganizationPostConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<OrganizationPost, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.OrganizationPostConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.OrganizationPostConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<OrganizationPost> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.OrganizationPostConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.OrganizationPostConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaConst.OrganizationPostConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.OrganizationPostConst.TagList);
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
        public override async Task<OrganizationPost> UpdateAsync(OrganizationPost entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.OrganizationPostConst.TagList, UmbrellaConst.OrganizationPostConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<OrganizationPost> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var updateTasks = entities.Select(c => UmbrellaConst.OrganizationPostConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaConst.OrganizationPostConst.TagList);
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
        public override async Task<OrganizationPost> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.OrganizationPostConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.OrganizationPostConst.Tag(id)]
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
        public override async Task<List<OrganizationPost>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.OrganizationPostConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.OrganizationPostConst.TagList]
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
        public override async Task<List<OrganizationPost>> GetListAsync(Expression<Func<OrganizationPost, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.OrganizationPostConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.OrganizationPostConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 获取列表

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="statuses"></param>
        /// <returns></returns>
        public async Task<List<OrganizationPost>> GetListAsync(List<Guid>? ids, List<int>? statuses)
        {
            string cacheKey = UmbrellaConst.OrganizationPostConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(ids, statuses));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    return query.WhereIf(ids != null && ids.Any(), c => ids.Contains(c.Id))
                                .WhereIf(statuses != null && statuses.Any(), c => statuses.Contains(c.Status))
                                .ToList();
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                 tagSelector: res => [UmbrellaConst.OrganizationPostConst.TagList]
                );
            return cacheValue;

        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="code"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="sorting"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<UmbrellaPagedResult<OrganizationPost>> GetPagedListAsync(string? code,string? name,int? status,DateTime? startDate,DateTime? endDate,int skipCount = 0,int maxResultCount = 10, string sorting="", bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.OrganizationPostConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(code, name, status, startDate, endDate, skipCount, maxResultCount, sorting, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    queryable = queryable
                        .WhereIf(!code.IsNullOrWhiteSpace(), c => c.PostCode.Contains(code))
                        .WhereIf(!name.IsNullOrWhiteSpace(), c => c.PostName.Contains(name))
                        .WhereIf(status.HasValue, c => c.Status == status)
                        .WhereIf(startDate.HasValue, c => c.CreationTime > startDate)
                        .WhereIf(endDate.HasValue, c => c.CreationTime <= endDate)
                        .OrderByDescending(e => e.CreationTime)
                        .OrderByIf<OrganizationPost, IQueryable<OrganizationPost>>(!sorting.IsNullOrWhiteSpace(), sorting);

                    var total = queryable.Count();

                    var list = await queryable
                    .OrderByIf<OrganizationPost, IQueryable<OrganizationPost>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));
                    return new UmbrellaPagedResult<OrganizationPost>(total, list);
                },
            TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
            tagSelector: res => [UmbrellaConst.OrganizationPostConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 根据名称获取数据

        /// <summary>
        /// 根据名称获取数据
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<OrganizationPost?> GetByName(string name)
        {
            string cacheKey = UmbrellaConst.OrganizationPostConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(name));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return (await GetQueryableAsync()).FirstOrDefault(c => c.PostName == name);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.OrganizationPostConst.Tag(res.Id)]
                );
            return cacheValue;
        }
        #endregion

        #region 根据编码获取数据

        /// <summary>
        /// 根据编码获取数据
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<OrganizationPost?> GetByCode(string code)
        {
            string cacheKey = UmbrellaConst.OrganizationPostConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(code));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return (await GetQueryableAsync()).FirstOrDefault(c => c.PostCode == code);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.OrganizationPostConst.Tag(res.Id)]
                );
            return cacheValue;
        }
        #endregion

        #endregion
    }
}
