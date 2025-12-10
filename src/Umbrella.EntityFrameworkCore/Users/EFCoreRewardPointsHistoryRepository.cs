using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Cache;
using Umbrella.Configurations;
using Umbrella.Directories;
using Umbrella.EntityFrameworkCore;
using Umbrella.Enums;
using Umbrella.Tools;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Users
{
    public class EFCoreRewardPointsHistoryRepository : EfCoreRepository<UmbrellaDbContext, RewardPointsHistory, Guid>, IRewardPointsHistoryRepository
    {
        #region Fields
        private readonly RewardPointsSettings _rewardPointsSettings;
        private readonly IAbpMultiRedisCache _cache;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public EFCoreRewardPointsHistoryRepository(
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
        public override async Task<RewardPointsHistory> InsertAsync(RewardPointsHistory entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.MeasureWeightConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<RewardPointsHistory> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.MeasureWeightConst.TagList);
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
        public override async Task DeleteAsync(RewardPointsHistory entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaConst.MeasureWeightConst.TagList, UmbrellaConst.MeasureWeightConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaConst.MeasureWeightConst.TagList, UmbrellaConst.MeasureWeightConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<RewardPointsHistory, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.MeasureWeightConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.MeasureWeightConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<RewardPointsHistory, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.MeasureWeightConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.MeasureWeightConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<RewardPointsHistory> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.MeasureWeightConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.MeasureWeightConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaConst.MeasureWeightConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.MeasureWeightConst.TagList);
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
        public override async Task<RewardPointsHistory> UpdateAsync(RewardPointsHistory entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.MeasureWeightConst.TagList, UmbrellaConst.MeasureWeightConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<RewardPointsHistory> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaConst.MeasureWeightConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaConst.MeasureWeightConst.TagList);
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
        public override async Task<RewardPointsHistory> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MeasureWeightConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MeasureWeightConst.Tag(id) }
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
        public override async Task<List<RewardPointsHistory>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MeasureWeightConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MeasureWeightConst.TagList }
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
        public override async Task<List<RewardPointsHistory>> GetListAsync(Expression<Func<RewardPointsHistory, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MeasureWeightConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MeasureWeightConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 加载奖励积分历史记录

        /// <summary>
        /// 分页查询奖励积分历史记录
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<UmbrellaPagedResult<RewardPointsHistory>> GetPagedListAsync(Guid userId, Guid? storeId, Guid? orderId, int? pointType, bool showNotActivated, DateTime? startTime, DateTime? endTime, int skipCount, int maxResultCount, string sorting = "", bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MeasureWeightConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(userId, storeId, orderId, pointType, showNotActivated, startTime, endTime, skipCount, maxResultCount));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = await GetRewardPointsQuery(userId, storeId, showNotActivated);

                    if (orderId.HasValue)
                    {
                        queryable = queryable.Where(historyEntry => historyEntry.UsedWithOrder == orderId.Value);
                    }


                    queryable = queryable.OrderByDescending(historyEntry => historyEntry.StartOnUtc)
                        .ThenByDescending(historyEntry => historyEntry.Id);

                    var total = queryable.Count();

                    var result = await queryable
                       .OrderByIf<RewardPointsHistory, IQueryable<RewardPointsHistory>>(!sorting.IsNullOrWhiteSpace(), sorting)
                       .PageBy(skipCount, maxResultCount)
                       .ToListAsync(GetCancellationToken(cancellationToken));

                    // 分页
                    return new UmbrellaPagedResult<RewardPointsHistory>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MeasureWeightConst.TagList }
                );
            return cacheValue;
        }

        #endregion

        #region 查询所有的记录

        /// <summary>
        /// 查询所有的记录
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回数据 列表</returns>
        public async Task<List<RewardPointsHistory>> GetAllListAsync(Guid userId, Guid storeId, Guid? orderId, int? pointType, DateTime? startTime, DateTime? endTime, bool showNotActivated = false)
        {
            string cacheKey = UmbrellaConst.MeasureWeightConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey("GetAllListAsync"));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetRewardPointsQuery(userId, storeId, showNotActivated);

                    query = query.WhereIf(orderId.HasValue, c => c.UsedWithOrder == orderId.Value)
                        .WhereIf(pointType.HasValue, c => c.PointType == pointType)
                        .WhereIf(startTime.HasValue, c => c.CreationTime >= startTime)
                         .WhereIf(endTime.HasValue, c => c.CreationTime <= endTime)
                        .OrderByDescending(historyEntry => historyEntry.StartOnUtc)
                        .ThenByDescending(historyEntry => historyEntry.Id);

                    var unsortedlist = await query.ToListAsync();

                    // 分页
                    return unsortedlist;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MeasureWeightConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 获得奖励积分余额

        /// <summary>
        /// 获得奖励积分余额
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="storeId">店铺ID</param>
        /// <returns>余额</returns>
        public async Task<int> GetRewardPointsBalance(Guid customerId, Guid storeId)
        {
            var query = (await GetRewardPointsQuery(customerId, storeId))
                .OrderByDescending(historyEntry => historyEntry.StartOnUtc).ThenByDescending(historyEntry => historyEntry.Id);

            // 第一个符合条件的历史记录条目的返回点余额
            return query.FirstOrDefault()?.PointsBalance ?? 0;
        }
        #endregion

        #region 每个订单获得减少的奖励积分余额

        /// <summary>
        /// 每个订单获得减少的奖励积分余额
        /// </summary>
        /// <param name="rewardPointsBalance">奖励积分余额</param>
        /// <returns>减少的余额</returns>
        public async Task<int> GetReducedPointsBalance(int rewardPointsBalance)
        {
            return await Task.Run(() =>
            {
                if (_rewardPointsSettings.MaximumRewardPointsToUsePerOrder > 0 && rewardPointsBalance > _rewardPointsSettings.MaximumRewardPointsToUsePerOrder)
                {
                    return _rewardPointsSettings.MaximumRewardPointsToUsePerOrder;
                }

                return rewardPointsBalance;
            });
        }
        #endregion

        #region 添加奖励积分历史记录

        /// <summary>
        /// 添加奖励积分历史记录
        /// </summary>
        /// <param name="customer">用户</param>
        /// <param name="points">要添加的点数</param>
        /// <param name="storeId">店铺ID</param>
        /// <param name="message">消息</param>
        /// <param name="usedWithOrder">兑换（消费）积分作为付款的顺序</param>
        /// <param name="usedAmount">使用量</param>
        /// <param name="activatingDate">激活奖励积分的日期和时间；为空则立即激活</param>
        /// <param name="endDate">奖励积分不再有效的日期和时间；传递null以添加日期无条件点数</param>
        /// <returns>奖励积分历史记录条目标识符</returns>
        public async Task<Guid> AddRewardPointsHistoryEntry(Guid userId, int points, Guid storeId, string message = "", Guid? usedWithOrder = null, int usedAmount = 0, DateTime? activatingDate = null, DateTime? endDate = null)
        {
            if (userId == Guid.Empty || storeId == Guid.Empty || (points < 0 && endDate.HasValue))
            {
                return Guid.Empty;
            }


            // 插入新的历史记录条目
            var newHistoryEntry = new RewardPointsHistory
            {
                UserId = userId,
                StoreId = storeId,
                Points = points,
                PointsBalance = activatingDate.HasValue ? null : await GetRewardPointsBalance(userId, storeId) + points,
                UsedAmount = usedAmount,
                Message = message,
                StartOnUtc = activatingDate ?? DateTime.UtcNow,
                EndDateUtc = endDate,
                ValidPoints = points > 0 ? points : null,
                UsedWithOrder = usedWithOrder,
            };
            var modle = await InsertAsync(newHistoryEntry);

            // 减少以前条目的有效点
            if (points >= 0)
            {
                return modle.Id;
            }

            var withValidPoints = (await GetRewardPointsQuery(userId, storeId))
                .Where(historyEntry => historyEntry.ValidPoints > 0)
                .OrderBy(historyEntry => historyEntry.StartOnUtc).ThenBy(historyEntry => historyEntry.Id).ToList();

            foreach (var historyEntry in withValidPoints)
            {
                points += historyEntry.ValidPoints.Value;
                historyEntry.ValidPoints = Math.Max(points, 0);
                await UpdateAsync(historyEntry);

                if (points >= 0)
                {
                    break;
                }
            }

            return modle.Id;
        }
        #endregion

        #region 当天是否存在数据

        /// <summary>
        /// 当天是否存在数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="type">数据类型</param>
        /// <returns>存在返回True,否则False</returns>
        public async Task<bool> IsExistForToday(Guid userId, RewardPointTypes type)
        {
            var query = (await GetQueryableAsync()).Where(p => p.UserId == userId && p.PointType == (int)type);

            var dt = DateTime.Now;
            var startTime = new DateTime(dt.Year, dt.Month, dt.Day, 0, 0, 0);
            var endTime = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);

            query = query.Where(c => c.CreationTime > startTime && c.CreationTime < endTime);

            return await query.AnyAsync();
        }
        #endregion

        #endregion

        #region Utilities

        #region 获取查询以加载奖励积分历史记录

        /// <summary>
        /// 获取查询以加载奖励积分历史记录
        /// </summary>
        /// <param name="customerId">加载所有客户标识符；传递给0</param>
        /// <param name="storeId">存储标识符；传递Null以加载所有记录</param>
        /// <param name="showNotActivated">是否加载尚未激活的奖励点数</param>
        /// <returns>查询加载奖励积分历史记录</returns>
        protected async Task<IQueryable<RewardPointsHistory>> GetRewardPointsQuery(Guid customerId, Guid? storeId, bool showNotActivated = false)
        {
            var query = await GetQueryableAsync();

            // 按客户筛选
            if (customerId != Guid.Empty)
            {
                query = query.Where(historyEntry => historyEntry.UserId == customerId);
            }

            // 按存储筛选
            if (!_rewardPointsSettings.PointsAccumulatedForAllStores && storeId != Guid.Empty)
            {
                query = query.Where(historyEntry => historyEntry.StoreId == storeId);
            }

            // 是否仅显示已激活的点
            if (!showNotActivated)
            {
                query = query.Where(historyEntry => historyEntry.StartOnUtc < DateTime.UtcNow);
            }

            // 更新积分余额
            await UpdateRewardPointsBalance(query);

            return query;
        }
        #endregion

        #region 如有必要，更新奖励积分余额

        /// <summary>
        /// 如有必要，更新奖励积分余额
        /// </summary>
        /// <param name="query">输入的查询</param>
        /// <returns>无返回值</returns>
        protected async Task UpdateRewardPointsBalance(IQueryable<RewardPointsHistory> query)
        {
            // 获取过期积分
            var nowUtc = DateTime.UtcNow;
            var expiredPoints = query
                .Where(historyEntry => historyEntry.EndDateUtc < nowUtc && historyEntry.ValidPoints > 0)
                .OrderBy(historyEntry => historyEntry.StartOnUtc).ThenBy(historyEntry => historyEntry.Id).ToList();

            // 减少余额的点
            foreach (var historyEntry in expiredPoints)
            {
                await InsertAsync(new RewardPointsHistory
                {
                    UserId = historyEntry.UserId,
                    StoreId = historyEntry.StoreId,
                    Points = -historyEntry.ValidPoints.Value,
                    Message = string.Format("RewardPoints.Expired", DateTimeHelper.ConvertToUserTime(historyEntry.StartOnUtc, DateTimeKind.Utc)),
                    StartOnUtc = historyEntry.EndDateUtc.Value,
                });

                historyEntry.ValidPoints = 0;
                await UpdateAsync(historyEntry);
            }

            // 获取还没有激活的积分
            var notActivatedPoints = query
                .Where(historyEntry => !historyEntry.PointsBalance.HasValue && historyEntry.StartOnUtc < nowUtc)
                .OrderBy(historyEntry => historyEntry.StartOnUtc).ThenBy(historyEntry => historyEntry.Id).ToList();
            if (!notActivatedPoints.Any())
            {
                return;
            }

            // 获得当前积分余额
            var currentPointsBalance = query
                .OrderByDescending(historyEntry => historyEntry.StartOnUtc).ThenByDescending(historyEntry => historyEntry.Id)
                .FirstOrDefault(historyEntry => historyEntry.PointsBalance.HasValue)
                ?.PointsBalance ?? 0;

            // 更新符合要求的记录
            foreach (var historyEntry in notActivatedPoints)
            {
                currentPointsBalance += historyEntry.Points;
                historyEntry.PointsBalance = currentPointsBalance;
                await UpdateAsync(historyEntry);
            }
        }
        #endregion

        #endregion
    }
}
