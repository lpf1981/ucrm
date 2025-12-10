using System;
using System.Linq;
using System.Collections.Generic;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Umbrella.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Umbrella.Cache;
using System.Linq.Expressions;

namespace Umbrella.Directories
{
    public class EFCoreMeasureDimensionRepository : EfCoreRepository<UmbrellaDbContext, MeasureDimension, Guid>, IMeasureDimensionRepository
    {
        #region Constructor
        private readonly IAbpMultiRedisCache _cache;
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据仓库</param>
        public EFCoreMeasureDimensionRepository(IDbContextProvider<UmbrellaDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<MeasureDimension> InsertAsync(MeasureDimension entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.MeasureDimensionConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<MeasureDimension> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.MeasureDimensionConst.TagList);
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
        public override async Task DeleteAsync(MeasureDimension entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaConst.MeasureDimensionConst.TagList, UmbrellaConst.MeasureDimensionConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaConst.MeasureDimensionConst.TagList, UmbrellaConst.MeasureDimensionConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<MeasureDimension, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.MeasureDimensionConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.MeasureDimensionConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<MeasureDimension, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.MeasureDimensionConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.MeasureDimensionConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<MeasureDimension> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.MeasureDimensionConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.MeasureDimensionConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaConst.MeasureDimensionConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.MeasureDimensionConst.TagList);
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
        public override async Task<MeasureDimension> UpdateAsync(MeasureDimension entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.MeasureDimensionConst.TagList, UmbrellaConst.MeasureDimensionConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<MeasureDimension> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaConst.MeasureDimensionConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaConst.MeasureDimensionConst.TagList);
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
        public override async Task<MeasureDimension> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MeasureDimensionConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.MeasureDimensionConst.Tag(id)]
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
        public override async Task<List<MeasureDimension>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MeasureDimensionConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.MeasureDimensionConst.TagList]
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
        public override async Task<List<MeasureDimension>> GetListAsync(Expression<Func<MeasureDimension, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MeasureDimensionConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate,includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.MeasureDimensionConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 按系统关键字获取度量维度

        /// <summary>
        /// 按系统关键字获取度量维度
        /// </summary>
        /// <param name="systemKeyword">系统关键字</param>
        /// <returns>测量尺寸</returns>
        public async Task<MeasureDimension> GetMeasureDimensionBySystemKeyword(string systemKeyword)
        {
            if (string.IsNullOrEmpty(systemKeyword))
            {
                return null;
            }
            string cacheKey = UmbrellaConst.MeasureDimensionConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(systemKeyword));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var measureDimensions = await (await GetQueryableAsync()).Where(c => c.SystemKeyword.ToLower() == systemKeyword.ToLower()).FirstOrDefaultAsync();

                    return measureDimensions;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.MeasureDimensionConst.Tag(res.Id)]
                );
            return cacheValue;

        }
        #endregion

        #region 获取所有度量维度

        /// <summary>
        /// 获取所有度量维度
        /// </summary>
        /// <param name="keyword">关键字</param>
        /// <param name="fromRatio">开始比率</param>
        /// <param name="toRatio">结束比率</param>
        /// <param name="skipCount">跳过的数据</param>
        /// <param name="maxResultCount">获取的数据大小</param>
        /// <param name="cancellationToken">取消异步令牌</param>
        /// <returns>测量尺寸</returns>
        public async Task<UmbrellaPagedResult<MeasureDimension>> GetPagedListAsync(string keyword, int? fromRatio, int? toRatio, int skipCount, int maxResultCount,string sorting="", CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MeasureDimensionConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, fromRatio, toRatio, sorting, skipCount, maxResultCount));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    query = query.WhereIf(!string.IsNullOrEmpty(keyword), c => c.Name.Contains(keyword) || c.SystemKeyword.Contains(keyword))
                            .WhereIf(fromRatio.HasValue, c => c.Ratio >= fromRatio.Value)
                            .WhereIf(toRatio.HasValue, c => c.Ratio < toRatio.Value);

                    var total = query.Count();

                    query = query.OrderBy(c => c.CreationTime).ThenBy(c => c.Id);

                    var unsortedlist = await query.Skip(skipCount).Take(maxResultCount).ToListAsync(cancellationToken);

                    // 分页
                    return new UmbrellaPagedResult<MeasureDimension>(total, unsortedlist);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.MeasureDimensionConst.TagList]
                );
            return cacheValue;
        }

        #endregion

        #region 拷贝度量信息

        /// <summary>
        /// 拷贝度量信息
        /// </summary>
        /// <param name="baseDimensionId">度量ID</param>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureDimension">源维度</param>
        /// <param name="targetMeasureDimension">目标尺寸</param>
        /// <param name="round">一个值，指示结果是否应该四舍五入</param>
        /// <returns>换算值</returns>
        public async Task<int> ConvertDimension(Guid baseDimensionId,int value,MeasureDimension sourceMeasureDimension,MeasureDimension targetMeasureDimension,bool round = true)
        {
            if (sourceMeasureDimension == null || targetMeasureDimension == null)
            {
                return 0;
            }

            var result = value;
            if (result != 0 && sourceMeasureDimension.Id != targetMeasureDimension.Id)
            {
                result = await ConvertToPrimaryMeasureDimension(baseDimensionId, result, sourceMeasureDimension);
                result = await ConvertFromPrimaryMeasureDimension(baseDimensionId, result, targetMeasureDimension);
            }

            if (round)
            {
                result = (int)Math.Round((decimal)result, 2);
            }

            return result;
        }
        #endregion

        #region 转换为主要度量维度

        /// <summary>
        /// 转换为主要度量维度
        /// </summary>
        /// <param name="baseDimensionId">度量ID</param>
        /// <param name="value">要转换的值</param>
        /// <param name="sourceMeasureDimension">源维度</param>
        /// <returns>换算值</returns>
        public async Task<int> ConvertToPrimaryMeasureDimension(Guid baseDimensionId,int value,MeasureDimension sourceMeasureDimension)
        {
            if (sourceMeasureDimension == null)
            {
                return 0;
            }

            var result = value;
            var baseDimensionIn = await GetAsync(baseDimensionId);
            if (result == 0 || sourceMeasureDimension.Id == baseDimensionIn.Id)
            {
                return result;
            }

            var exchangeRatio = sourceMeasureDimension.Ratio;
            if (exchangeRatio == 0)
            {
                throw new Exception($"Exchange ratio not set for dimension [{sourceMeasureDimension.Name}]");
            }

            result = result / exchangeRatio;

            return result;
        }
        #endregion

        #region 从主维度转换

        /// <summary>
        /// 从主维度转换
        /// </summary>
        /// <param name="baseDimensionId">度量ID</param>
        /// <param name="value">要转换的值</param>
        /// <param name="targetMeasureDimension">目标尺寸</param>
        /// <returns>换算值</returns>
        public async Task<int> ConvertFromPrimaryMeasureDimension(Guid baseDimensionId,int value,MeasureDimension targetMeasureDimension)
        {
            if (targetMeasureDimension == null)
            {
                return 0;
            }

            var result = value;
            var baseDimensionIn = await GetAsync(baseDimensionId);
            if (result == 0 || targetMeasureDimension.Id == baseDimensionIn.Id)
            {
                return result;
            }

            var exchangeRatio = targetMeasureDimension.Ratio;
            if (exchangeRatio == 0)
            {
                throw new Exception($"Exchange ratio not set for dimension [{targetMeasureDimension.Name}]");
            }

            result = result * exchangeRatio;

            return result;
        }
        #endregion

        #endregion
    }
}
