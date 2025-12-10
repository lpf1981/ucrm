using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Cache;
using Umbrella.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Directories
{
    public class EFCoreCountryRegionRepository : EfCoreRepository<UmbrellaDbContext, CountryRegion, Guid>, ICountryRegionRepository
    {
        #region Fields
        private readonly IAbpMultiRedisCache _cache;
        #endregion

        #region Constructor

        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据库</param>
        public EFCoreCountryRegionRepository(IDbContextProvider<UmbrellaDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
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
        public override async Task<CountryRegion> InsertAsync(CountryRegion entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.CountryRegionConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<CountryRegion> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.CountryRegionConst.TagList);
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
        public override async Task DeleteAsync(CountryRegion entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaConst.CountryRegionConst.TagList, UmbrellaConst.CountryRegionConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaConst.CountryRegionConst.TagList, UmbrellaConst.CountryRegionConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<CountryRegion, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.CountryRegionConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.CountryRegionConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<CountryRegion, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.CountryRegionConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.CountryRegionConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<CountryRegion> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.CountryRegionConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.CountryRegionConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaConst.CountryRegionConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.CountryRegionConst.TagList);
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
        public override async Task<CountryRegion> UpdateAsync(CountryRegion entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.CountryRegionConst.TagList, UmbrellaConst.CountryRegionConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<CountryRegion> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaConst.CountryRegionConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaConst.CountryRegionConst.TagList);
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
        public override async Task<CountryRegion> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.CountryRegionConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.CountryRegionConst.Tag(id) }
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
        public override async Task<List<CountryRegion>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.CountryRegionConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.CountryRegionConst.TagList }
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
        public override async Task<List<CountryRegion>> GetListAsync(Expression<Func<CountryRegion, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.CountryRegionConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.CountryRegionConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 分页获取国家信息

        /// <summary>
        /// 分页获取国家信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<UmbrellaPagedResult<CountryRegion>> GetPagedListAsync(string keyword,bool? showHidden, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.CountryRegionConst.PagedCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(keyword, skipCount, maxResultCount, sorting, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    query = query.WhereIf(showHidden.HasValue, c => c.Published == showHidden.Value)
                        .WhereIf(!string.IsNullOrEmpty(keyword), c => c.Name.Contains(keyword));

                    int total = query.Count();

                    var result = await query
                               .OrderBy(c => c.CreationTime).ThenBy(c => c.DisplayOrder).ThenBy(c => c.Id)
                               .OrderByIf<CountryRegion, IQueryable<CountryRegion>>(!sorting.IsNullOrWhiteSpace(), sorting)
                               .PageBy(skipCount, maxResultCount)
                    .ToListAsync(GetCancellationToken(cancellationToken));

                    return new UmbrellaPagedResult<CountryRegion>(total, result);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.CountryRegionConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 获取全部数据

        /// <summary>
        /// 获取全部数据
        /// </summary>
        /// <param name="isDefault">为True时，只查询当前地区的数据</param>
        /// <returns>返回全部</returns>
        public async Task<List<CountryRegion>> AllCountryListAsync(bool isDefault)
        {
            string cacheKey = UmbrellaConst.CountryRegionConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(AllCountryListAsync, isDefault));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    if (isDefault)
                    {
                        CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
                        query = query.Where(c => c.TwoLetterIsoCode == currentCulture.Name);
                    }

                    var list = await query.ToListAsync();
                    return list;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.CountryRegionConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 按标识符获取国家

        /// <summary>
        /// 按标识符获取国家
        /// </summary>
        /// <param name="countryIds">国家ID数组</param>
        /// <returns>国家信息列表</returns>
        public async Task<List<CountryRegion>> GetCountriesByIdsAsync(Guid[] countryIds)
        {
            if (countryIds == null || countryIds.Length == 0)
            {
                return new List<CountryRegion>();
            }

            string cacheKey = UmbrellaConst.CountryRegionConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey("GetCountriesByIdsAsync", countryIds));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    query = query.Where(c => countryIds.Contains(c.Id));
                    var countries = await query.ToListAsync();

                    return countries;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.CountryRegionConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 通过两个字母的ISO代码获取国家

        /// <summary>
        /// 通过两个字母的ISO代码获取国家
        /// </summary>
        /// <param name="twoLetterIsoCode">国家两字母ISO代码</param>
        /// <returns>国家信息</returns>
        public async Task<CountryRegion> GetCountryByTwoLetterIsoCodeAsync(string twoLetterIsoCode)
        {
            if (string.IsNullOrEmpty(twoLetterIsoCode))
            {
                return null;
            }
            string cacheKey = UmbrellaConst.CountryRegionConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(twoLetterIsoCode));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    query = query.Where(c => c.TwoLetterIsoCode == twoLetterIsoCode.Trim().ToUpper());
                    var model = await query.FirstOrDefaultAsync();

                    return model;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.CountryRegionConst.Tag(res.Id) }
                );
            return cacheValue;
        }
        #endregion

        #region 通过三个字母的ISO代码获取国家

        /// <summary>
        /// 通过三个字母的ISO代码获取国家
        /// </summary>
        /// <param name="threeLetterIsoCode">国家三字母ISO代码</param>
        /// <returns>国家信息</returns>
        public async Task<CountryRegion> GetCountryByThreeLetterIsoCodeAsync(string threeLetterIsoCode)
        {
            if (string.IsNullOrEmpty(threeLetterIsoCode))
            {
                return null;
            }

            string cacheKey = UmbrellaConst.CountryRegionConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey("GetCountryByThreeLetterIsoCodeAsync", threeLetterIsoCode));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = from c in await GetQueryableAsync()
                                where c.ThreeLetterIsoCode == threeLetterIsoCode
                                select c;

                    var model = await query.FirstOrDefaultAsync();

                    return model;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.CountryRegionConst.Tag(res.Id) }
                );
            return cacheValue;
        }
        #endregion

        #region 删除地区信息

        /// <summary>
        /// 删除地区信息
        /// </summary>
        /// <param name="regionalId">地区信息ID</param>
        /// <returns>无返回值</returns>
        public async Task DeleteRegionalAsync(Guid regionalId)
        {
            if (regionalId == Guid.Empty)
            {
                throw new ArgumentNullException("");
            }

            var subs = (await GetQueryableAsync()).Where(c => c.ParentId == regionalId).Any();
            if (subs)
            {
                throw new ArgumentNullException(string.Empty);
            }

            await DeleteAsync(regionalId);
        }
        #endregion

        #region 通过缩写获取地区信息

        /// <summary>
        /// 通过缩写获取地区信息
        /// </summary>
        /// <param name="abbreviation">地区缩写</param>
        /// <returns>省的信息</returns>
        public async Task<CountryRegion> GetRegionalByAbbreviationAsync(string abbreviation)
        {
            if (string.IsNullOrEmpty(abbreviation))
            {
                return null;
            }

            string cacheKey = UmbrellaConst.CountryRegionConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey("GetRegionalByAbbreviationAsync", abbreviation));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = (await GetQueryableAsync()).Where(state => state.Abbreviation == abbreviation);

                    var result = await query.FirstOrDefaultAsync();

                    return result;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.CountryRegionConst.Tag(res.Id) }
                );
            return cacheValue;
        }
        #endregion

        #region  按地区标识符获取地区集合

        /// <summary>
        /// 按地区标识符获取地区集合
        /// </summary>
        /// <param name="countryId">国家ID</param>
        /// <param name="showHidden">指示是否显示隐藏记录的值</param>
        /// <returns>省份信息</returns>
        public async Task<List<CountryRegion>> GetRegionalByCountryIdAsync(Guid countryId, bool showHidden = false)
        {
            string cacheKey = UmbrellaConst.CountryRegionConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(countryId, showHidden));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = from sp in await GetQueryableAsync()
                                orderby sp.DisplayOrder, sp.Name
                                where sp.ParentNotes.Contains(countryId.ToString()) &&
                                (showHidden || sp.Published)
                                select sp;
                    var regional = await query.ToListAsync();

                    regional = regional.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToList();

                    return regional;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.CountryRegionConst.TagList }
                );
            return cacheValue;

        }
        #endregion

        public async Task<string> GetNameByIdAsync(Guid id)
        {
            var query = await GetQueryableAsync();
            return await query.Where(c => c.Id == id).Select(c => c.Name).FirstOrDefaultAsync();
        }

        #region
        public async Task<string> GetAreaFullNameAsync(Guid ararId)
        {
            return "";
        }
        #endregion

        #endregion
    }
}
