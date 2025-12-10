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

namespace Umbrella.Social
{
    public class EFCoreSocialUserRepository : EfCoreRepository<UmbrellaDbContext, SocialUser, Guid>, ISocialUserRepository
    {
        #region Filter
        private readonly IAbpMultiRedisCache _cache;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public EFCoreSocialUserRepository(
            IDbContextProvider<UmbrellaDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<SocialUser> InsertAsync(SocialUser entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.SocialUserConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<SocialUser> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.SocialUserConst.TagList);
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
        public override async Task DeleteAsync(SocialUser entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaConst.SocialUserConst.TagList, UmbrellaConst.SocialUserConst.Tag(entity.Id)]);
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

            await _cache.RemoveByTagAsync([UmbrellaConst.SocialUserConst.TagList, UmbrellaConst.SocialUserConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<SocialUser, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.SocialUserConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.SocialUserConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<SocialUser, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.SocialUserConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.SocialUserConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<SocialUser> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.SocialUserConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.SocialUserConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaConst.SocialUserConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.SocialUserConst.TagList);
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
        public override async Task<SocialUser> UpdateAsync(SocialUser entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.SocialUserConst.TagList, UmbrellaConst.SocialUserConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<SocialUser> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaConst.SocialUserConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaConst.SocialUserConst.TagList);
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
        public override async Task<SocialUser> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.SocialUserConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.SocialUserConst.Tag(id)]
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
        public override async Task<List<SocialUser>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.SocialUserConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.SocialUserConst.TagList]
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
        public override async Task<List<SocialUser>> GetListAsync(Expression<Func<SocialUser, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.SocialUserConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.SocialUserConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="type">社交类型</param>
        /// <param name="code">认证 code</param>
        /// <param name="state">状态</param>
        /// <returns>返回数据</returns>
        public async Task<SocialUser> GetAsync(int type, string code, string state)
        {
            string cacheKey = UmbrellaConst.SocialUserConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(type, code, state));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await GetAsync(c => c.Type == type && c.Code == code && c.State == state);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.SocialUserConst.Tag(res.Id)]
                );
            return cacheValue;
            
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="type">社交类型</param>
        /// <param name="openid">openid</param>
        /// <returns>返回数据</returns>
        public async Task<SocialUser> GetAsync(int type, string openid)
        {
            string cacheKey = UmbrellaConst.SocialUserConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(type, openid));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await GetAsync(c => c.Type == type && c.Openid == openid);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.SocialUserConst.Tag(res.Id)]
                );
            return cacheValue;
            
        }
        #endregion

        #region 根据IDS获取列表

        /// <summary>
        /// 根据IDS获取列表
        /// </summary>
        /// <param name="ids">id列表</param>
        /// <returns>返回列表</returns>
        public async Task<List<SocialUser>> GetListAsync(List<Guid> ids)
        {
            return await GetListAsync(c => ids.Contains(c.Id));
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="type">社区平台类型</param>
        /// <param name="nickname">昵称</param>
        /// <param name="openid">open id</param>
        /// <param name="startDate">开始时间</param>
        /// <param name="endDate">结束时间</param>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns></returns>
        public async Task<UmbrellaPagedResult<SocialUser>> GetPagedListAsync(int? type,string? nickname,string? openid,DateTime? startDate,DateTime? endDate,int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.SocialUserConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(type, nickname, openid, startDate, endDate,sorting, skipCount, maxResultCount));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();
                    queryable = queryable.WhereIf(type.HasValue, c => c.Type == type)
                                         .WhereIf(!string.IsNullOrEmpty(nickname), c => c.Nickname.Contains(nickname))
                                         .WhereIf(!string.IsNullOrEmpty(openid), c => c.Openid == openid)
                                         .WhereIf(startDate.HasValue, c => c.CreationTime >= startDate)
                                         .WhereIf(endDate.HasValue, c => c.CreationTime < startDate)
                                         .OrderByDescending(c => c.Id);

                    int total = queryable.Count();
                    var result = await queryable
                      .OrderByIf<SocialUser, IQueryable<SocialUser>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                      .ToListAsync(GetCancellationToken(cancellationToken));

                    return new UmbrellaPagedResult<SocialUser>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.SocialUserConst.TagList]
                );
            return cacheValue;

        }
        #endregion

        #endregion
    }
}
