using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Directories
{
    /// <summary>
    /// 国家信息的业务类
    /// </summary>
    public interface ICountryRegionAppService : IApplicationService
    {
        #region 分页获取国家信息

        /// <summary>
        /// 分页获取国家信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<PagedResultDto<CountryRegionDto>> GetPagedListAsync(PagedCountryRegionDto input);
        #endregion

        #region 获取全部数据

        /// <summary>
        /// 获取全部数据
        /// </summary>
        /// <param name="isDefault">为True时，只查询当前地区的数据</param>
        /// <returns>返回全部</returns>
        Task<List<CountryRegionDto>> AllCountryListAsync(bool isDefault);
        #endregion

        #region 获取全部数据

        /// <summary>
        /// 获取全部数据
        /// </summary>
        /// <param name="isDefault">为True时，只查询当前地区的数据</param>
        /// <returns>返回全部</returns>
        Task<List<CountryRegionDto>> AllCountryListAsync(Guid parentId);
        #endregion

        #region 删除国家/地区

        /// <summary>
        /// 删除国家/地区
        /// </summary>
        /// <param name="input">国家ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid input);
        #endregion

        #region  按ID获取国家信息

        /// <summary>
        /// 按ID获取国家信息
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>返回对应数据</returns>
        Task<CountryRegionDto> GetAsync(Guid input);
        #endregion

        #region 按标识符获取国家

        /// <summary>
        /// 按标识符获取国家
        /// </summary>
        /// <param name="countryIds">国家ID数组</param>
        /// <returns>国家信息列表</returns>
        Task<List<CountryRegionDto>> GetCountriesByIdsAsync(Guid[] countryIds);
        #endregion

        #region 插入国家/地区

        /// <summary>
        /// 插入国家/地区
        /// </summary>
        /// <param name="input">国家信息</param>
        /// <returns>返回国家信息</returns>
        Task<Guid> CreateAsync(CreateCountryRegionDto input);
        #endregion

        #region 更新国家/地区

        /// <summary>
        /// 更新国家/地区
        /// </summary>
        /// <param name="input">国家信息</param>
        /// <returns>返回国家信息</returns>
        Task<bool> UpdateAsync(CountryRegionDto input);
        #endregion

        #region 通过缩写获取地区信息

        /// <summary>
        /// 通过缩写获取地区信息
        /// </summary>
        /// <param name="abbreviation">地区缩写</param>
        /// <returns>省的信息</returns>
        Task<CountryRegionDto> GetRegionalByAbbreviationAsync(string abbreviation);
        #endregion

        #region  按地区标识符获取地区集合

        /// <summary>
        /// 按地区标识符获取地区集合
        /// </summary>
        /// <param name="countryId">国家ID</param>
        /// <param name="showHidden">指示是否显示隐藏记录的值</param>
        /// <returns>省份信息</returns>
        Task<List<CountryRegionDto>> GetRegionalByCountryIdAsync(Guid countryId, bool showHidden = false);
        #endregion

        #region 根据ID获取名称

        /// <summary>
        /// 根据ID获取名称
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<string> GetNameByIdAsync(Guid id);
        #endregion

        #region 获取地区全名
        Task<string> GetAreaFullName(Guid ararId);
        #endregion

        #region 通过两个字母的ISO代码获取国家

        /// <summary>
        /// 通过两个字母的ISO代码获取国家
        /// </summary>
        /// <param name="twoLetterIsoCode">国家两字母ISO代码</param>
        /// <returns>国家信息</returns>
        Task<CountryRegionDto> GetCountryByTwoLetterIsoCodeAsync(string twoLetterIsoCode);
        #endregion

        #region 通过三个字母的ISO代码获取国家

        /// <summary>
        /// 通过三个字母的ISO代码获取国家
        /// </summary>
        /// <param name="threeLetterIsoCode">国家三字母ISO代码</param>
        /// <returns>国家信息</returns>
        Task<CountryRegionDto> GetCountryByThreeLetterIsoCodeAsync(string threeLetterIsoCode);
        #endregion

    }
}
