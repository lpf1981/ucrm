using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Directories
{
    public interface ICountryRegionRepository : IRepository<CountryRegion, Guid>
    {
        /// <summary>
        /// 分页获取国家信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<UmbrellaPagedResult<CountryRegion>> GetPagedListAsync(string keyword, bool? showHidden, int skipCount, int maxResultCount, string sorting="", bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取全部数据
        /// </summary>
        /// <param name="isDefault">为true时，只查询当前地区的数据</param>
        /// <returns>返回全部</returns>
        Task<List<CountryRegion>> AllCountryListAsync(bool isDefault);

        /// <summary>
        /// 按标识符获取国家
        /// </summary>
        /// <param name="countryIds">国家ID数组</param>
        /// <returns>国家信息列表</returns>
        Task<List<CountryRegion>> GetCountriesByIdsAsync(Guid[] countryIds);

        /// <summary>
        /// 通过两个字母的ISO代码获取国家
        /// </summary>
        /// <param name="twoLetterIsoCode">国家两字母ISO代码</param>
        /// <returns>国家信息</returns>
        Task<CountryRegion> GetCountryByTwoLetterIsoCodeAsync(string twoLetterIsoCode);

        /// <summary>
        /// 通过三个字母的ISO代码获取国家
        /// </summary>
        /// <param name="threeLetterIsoCode">国家三字母ISO代码</param>
        /// <returns>国家信息</returns>
        Task<CountryRegion> GetCountryByThreeLetterIsoCodeAsync(string threeLetterIsoCode);

        /// <summary>
        /// 通过缩写获取地区信息
        /// </summary>
        /// <param name="abbreviation">地区缩写</param>
        /// <returns>省的信息</returns>
        Task<CountryRegion> GetRegionalByAbbreviationAsync(string abbreviation);

        /// <summary>
        /// 按地区标识符获取地区集合
        /// </summary>
        /// <param name="countryId">国家ID</param>
        /// <param name="showHidden">指示是否显示隐藏记录的值</param>
        /// <returns>省份信息</returns>
        Task<List<CountryRegion>> GetRegionalByCountryIdAsync(Guid countryId, bool showHidden = false);

        Task<string> GetNameByIdAsync(Guid id);

        Task<string> GetAreaFullNameAsync(Guid ararId);
    }
}
