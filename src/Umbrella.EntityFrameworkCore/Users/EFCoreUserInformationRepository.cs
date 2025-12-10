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
using Umbrella.Statistics;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Users
{
    public class EFCoreUserInformationRepository : EfCoreRepository<UmbrellaDbContext, UserInformation, Guid>, IUserInformationRepository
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
        public EFCoreUserInformationRepository(
            IAbpMultiRedisCacheFactory factory,
            IDbContextProvider<UmbrellaDbContext> dbContextProvider)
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
        public override async Task<UserInformation> InsertAsync(UserInformation entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.UserInformationConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<UserInformation> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.UserInformationConst.TagList);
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
        public override async Task DeleteAsync(UserInformation entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaConst.UserInformationConst.TagList, UmbrellaConst.UserInformationConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaConst.UserInformationConst.TagList, UmbrellaConst.UserInformationConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<UserInformation, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.UserInformationConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.UserInformationConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<UserInformation, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.UserInformationConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.UserInformationConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<UserInformation> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.UserInformationConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.UserInformationConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaConst.UserInformationConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.UserInformationConst.TagList);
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
        public override async Task<UserInformation> UpdateAsync(UserInformation entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.UserInformationConst.TagList, UmbrellaConst.UserInformationConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<UserInformation> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaConst.UserInformationConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaConst.UserInformationConst.TagList);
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
        public override async Task<UserInformation> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.UserInformationConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserInformationConst.Tag(id)]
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
        public override async Task<List<UserInformation>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.UserInformationConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserInformationConst.TagList]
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
        public override async Task<List<UserInformation>> GetListAsync(Expression<Func<UserInformation, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.UserInformationConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserInformationConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 获取用户下级用户

        /// <summary>
        /// 获取用户下级用户
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回下级列表</returns>
        public async Task<List<Guid>> GetSubordinateId(Guid userId)
        {
            string cacheKey = UmbrellaConst.UserInformationConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(userId));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();

                    return query.Where(c => c.SuperiorId == userId).Select(c => c.UserId).ToList();
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserInformationConst.TagList]
                );
            return cacheValue;

        }

        #endregion

        public async Task<List<MemberAreaStatisticsModel>> GetSummaryListByAreaIdAsync()
        {
            string cacheKey = UmbrellaConst.UserInformationConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey());

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var result = await (await GetQueryableAsync())
                    .GroupBy(u => u.StateProvinceId)
                    .Select(g => new MemberAreaStatisticsModel
                    {
                        AreaId = g.Key,
                        UserCount = g.Count()
                    }).ToListAsync();

                    return result;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserInformationConst.TagList]
                );
            return cacheValue;

        }

        public async Task<List<MemberSexStatisticsModel>> GetSummaryListBySexAsync()
        {
            string cacheKey = UmbrellaConst.UserInformationConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey());

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var result = await (await GetQueryableAsync())
                        .GroupBy(u => u.Sex)
                        .Select(g => new MemberSexStatisticsModel
                        {
                            Sex = g.Key,
                            UserCount = g.Count()
                        })
                        .ToListAsync();

                    return result;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserInformationConst.TagList]
                );
            return cacheValue;

        }

        public async Task<List<MemberTerminalStatisticsModel>> GetSummaryListByRegisterTerminalAsync()
        {
            string cacheKey = UmbrellaConst.UserInformationConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey());

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var result = await (await GetQueryableAsync())
                    .GroupBy(u => u.RegisterTerminal)
                    .Select(g => new MemberTerminalStatisticsModel
                    {
                        Terminal = g.Key,
                        UserCount = g.Count()
                    })
                    .ToListAsync();

                    return result;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserInformationConst.TagList]
                );
            return cacheValue;
        }

        public async Task<int> GetUserCountAsync(DateTime? beginTime, DateTime? endTime)
        {
            var query = await GetQueryableAsync();

            if (beginTime.HasValue)
                query = query.Where(u => u.CreationTime >= beginTime.Value);

            if (endTime.HasValue)
                query = query.Where(u => u.CreationTime <= endTime.Value);

            return await query.CountAsync();
        }

        public async Task<int> GetVisitUserCountAsync(int? userType, DateTime? beginTime, DateTime? endTime)
        {
            var query = (await GetQueryableAsync())
                          .WhereIf(userType.HasValue, u => u.UserType == userType)
                          .WhereIf(beginTime.HasValue, u => u.LoginTime >= beginTime.Value)
                          .WhereIf(endTime.HasValue, u => u.LoginTime <= endTime.Value);

            return await query.CountAsync();
        }
        public async Task<int> GetIpCountAsync(int? userType, DateTime? beginTime, DateTime? endTime)
        {
            var query = (await GetQueryableAsync())
              .WhereIf(userType.HasValue, u => u.UserType == userType)
              .WhereIf(beginTime.HasValue, u => u.LoginTime >= beginTime.Value)
              .WhereIf(endTime.HasValue, u => u.LoginTime <= endTime.Value);

            return await query.GroupBy(u => u.LoginIp).CountAsync();
        }

        public async Task<List<MemberRegisterCountModel>> GetListByCreateTimeBetweenAsync(DateTime beginTime, DateTime endTime)
        {
            string cacheKey = UmbrellaConst.UserInformationConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(beginTime, endTime));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var list = (await GetQueryableAsync())
                    .Where(u => u.CreationTime >= beginTime && u.CreationTime <= endTime).ToList();

                    var result = list.GroupBy(u => u.CreationTime.Date)
                          .OrderBy(g => g.Key)
                         .Select(g => new MemberRegisterCountModel
                         {
                             Date = g.Key.ToString("yyyy-MM-dd"),
                             Count = g.Count()
                         })
                         .ToList();

                    return result;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserInformationConst.TagList]
                );
            return cacheValue;


        }
        #endregion
    }
}
