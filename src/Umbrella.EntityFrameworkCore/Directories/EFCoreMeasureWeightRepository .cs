using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Umbrella.Cache;
using Umbrella.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Directories
{
    /// <summary>
    /// 度量权重数据仓储
    /// </summary>
    public class EFCoreMeasureWeightRepository : EfCoreRepository<UmbrellaDbContext, MeasureWeight, Guid>, IMeasureWeightRepository
    {
        #region Fields
        private readonly IAbpMultiRedisCache _cache;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据仓库</param>
        public EFCoreMeasureWeightRepository(IDbContextProvider<UmbrellaDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<MeasureWeight> InsertAsync(MeasureWeight entity, bool autoSave = false, CancellationToken cancellationToken = default)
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
        public override async Task InsertManyAsync(IEnumerable<MeasureWeight> entities, bool autoSave = false, CancellationToken cancellationToken = default)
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
        public override async Task DeleteAsync(MeasureWeight entity, bool autoSave = false, CancellationToken cancellationToken = default)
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
        public override async Task DeleteAsync(Expression<Func<MeasureWeight, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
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
        public override async Task DeleteDirectAsync(Expression<Func<MeasureWeight, bool>> predicate, CancellationToken cancellationToken = default)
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
        public override async Task DeleteManyAsync(IEnumerable<MeasureWeight> entities, bool autoSave = false, CancellationToken cancellationToken = default)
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
        public override async Task<MeasureWeight> UpdateAsync(MeasureWeight entity, bool autoSave = false, CancellationToken cancellationToken = default)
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
        public override async Task UpdateManyAsync(IEnumerable<MeasureWeight> entities, bool autoSave = false, CancellationToken cancellationToken = default)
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
        public override async Task<MeasureWeight> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MeasureWeightConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.MeasureWeightConst.Tag(id)]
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
        public override async Task<List<MeasureWeight>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MeasureWeightConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.MeasureWeightConst.TagList]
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
        public override async Task<List<MeasureWeight>> GetListAsync(Expression<Func<MeasureWeight, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MeasureWeightConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate,includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.MeasureWeightConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 按系统关键字获取度量权重

        /// <summary>
        /// 按系统关键字获取度量权重
        /// </summary>
        /// <param name="systemKeyword">系统关键字</param>
        /// <returns>度量权重</returns>
        public async Task<MeasureWeight> GetMeasureWeightBySystemKeyword(string systemKeyword)
        {
            if (string.IsNullOrEmpty(systemKeyword))
            {
                return null;
            }

            string cacheKey = UmbrellaConst.MeasureWeightConst.CacheKeyByCondition(systemKeyword);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var measureWeight = await (await GetQueryableAsync()).Where(c => c.SystemKeyword.ToLower() == systemKeyword.ToLower()).FirstOrDefaultAsync();

                    return measureWeight;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MeasureWeightConst.Tag(res.Id) }
                );
            return cacheValue;
        }
        #endregion

        #region 获取所有度量权重

        /// <summary>
        /// 获取所有度量权重
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="fromRatio">开始比率</param>
        /// <param name="toRatio">结束比率</param>
        /// <param name="skipCount">跳过的数据</param>
        /// <param name="maxResultCount">获取的数据大小</param>
        /// <param name="cancellationToken">取消异步令牌</param>
        /// <returns>度量权重</returns>
        public async Task<UmbrellaPagedResult<MeasureWeight>> GetPagedListAsync(string keyword, int? fromRatio, int? toRatio, int skipCount, int maxResultCount, string sorting = "", bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MeasureWeightConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, fromRatio, toRatio, sorting,skipCount, maxResultCount));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    queryable = queryable.WhereIf(!string.IsNullOrEmpty(keyword), c => c.Name.Contains(keyword) || c.SystemKeyword.Contains(keyword))
                            .WhereIf(fromRatio.HasValue, c => c.Ratio >= fromRatio.Value)
                            .WhereIf(toRatio.HasValue, c => c.Ratio < toRatio.Value);

                    var total = queryable.Count();

                    var result = await queryable
                        .OrderByIf<MeasureWeight, IQueryable<MeasureWeight>>(!sorting.IsNullOrWhiteSpace(), sorting)
                    .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    // 分页
                    return new UmbrellaPagedResult<MeasureWeight>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.MeasureWeightConst.TagList]
                );
            return cacheValue;

        }
        #endregion

        #region 转换权重

        /// <summary>
        /// 转换权重
        /// </summary>
        /// <param name="baseDimensionId">默认ID</param>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureWeight">原数据</param>
        /// <param name="targetMeasureWeight">目标数据</param>
        /// <param name="round">一个值，指示结果是否应该四舍五入</param>
        /// <returns>转换后的值</returns>
        public async Task<int> ConvertWeight(Guid baseDimensionId,int value,MeasureWeight sourceMeasureWeight,MeasureWeight targetMeasureWeight,bool round = true)
        {
            if (sourceMeasureWeight == null || targetMeasureWeight == null)
            {
                return 0;
            }

            var result = value;
            if (result != 0 && sourceMeasureWeight.Id != targetMeasureWeight.Id)
            {
                result = await ConvertToPrimaryMeasureWeight(baseDimensionId, result, sourceMeasureWeight);
                result = await ConvertFromPrimaryMeasureWeight(baseDimensionId, result, targetMeasureWeight);
            }

            if (round)
            {
                result = (int)Math.Round((decimal)result, 2);
            }

            return result;
        }
        #endregion

        #region 转换为主要度量权重

        /// <summary>
        /// 转换为主要度量权重
        /// </summary>
        /// <param name="baseDimensionId">默认ID</param>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureWeight">原数据</param>
        /// <returns>转换后的值</returns>
        public async Task<int> ConvertToPrimaryMeasureWeight(Guid baseDimensionId, int value, MeasureWeight sourceMeasureWeight)
        {
            if (sourceMeasureWeight == null)
            {
                return 0;
            }

            var result = value;
            var baseWeightIn = await GetAsync(baseDimensionId);
            if (result == 0 || sourceMeasureWeight.Id == baseWeightIn.Id)
            {
                return result;
            }

            var exchangeRatio = sourceMeasureWeight.Ratio;
            if (exchangeRatio == 0)
            {
                throw new Exception($"Exchange ratio not set for weight [{sourceMeasureWeight.Name}]");
            }

            result = result / exchangeRatio;

            return result;
        }
        #endregion

        #region 从主权重转换

        /// <summary>
        /// 从主权重转换
        /// </summary>
        /// <param name="baseDimensionId">默认ID</param>
        /// <param name="value">要转换的值</param>
        /// <param name="targetMeasureWeight">目标数据</param>
        /// <returns>转换后的值</returns>
        public async Task<int> ConvertFromPrimaryMeasureWeight(
            Guid baseDimensionId,
            int value,
            MeasureWeight targetMeasureWeight)
        {
            if (targetMeasureWeight == null)
            {
                throw new ArgumentNullException(nameof(targetMeasureWeight));
            }

            var result = value;
            var baseWeightIn = await GetAsync(baseDimensionId);
            if (result == 0 || targetMeasureWeight.Id == baseWeightIn.Id)
            {
                return result;
            }

            var exchangeRatio = targetMeasureWeight.Ratio;
            if (exchangeRatio == 0)
            {
                throw new Exception($"Exchange ratio not set for weight [{targetMeasureWeight.Name}]");
            }

            result = result * exchangeRatio;

            return result;
        }
        #endregion

        #endregion
    }
}
