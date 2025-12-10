/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：国家信息的业务类
* │　作    者：David.Liu
* │
* │　版    本：0.01
* │　创建时间：chingcy - 20201020
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Users
* │　类    名：CountryService
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Directories
{
    /// <summary>
    /// 国家信息的业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class CountryRegionAppService : ApplicationService, ICountryRegionAppService
    {
        #region Fields
        private readonly ICountryRegionRepository _regionalRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">国家</param>
        /// <param name="regionalRepository">地区</param>
        public CountryRegionAppService(
            ICountryRegionRepository regionalRepository)
        {
            _regionalRepository = regionalRepository;
        }

        #endregion

        #region Methods

        #region 分页获取国家信息

        /// <summary>
        /// 分页获取国家信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<CountryRegionDto>> GetPagedListAsync(PagedCountryRegionDto input)
        {
            var result = await _regionalRepository.GetPagedListAsync(input.Keyword, input.IsShow, input.SkipCount, input.MaxResultCount);

            var list = ObjectMapper.Map<List<CountryRegion>, List<CountryRegionDto>>(result.Items);

            return new PagedResultDto<CountryRegionDto>(result.TotalCount, list);
        }
        #endregion

        #region 获取全部数据

        /// <summary>
        /// 获取全部数据
        /// </summary>
        /// <param name="isDefault">为true时，只查询当前地区的数据</param>
        /// <returns>返回全部</returns>
        public async Task<List<CountryRegionDto>> AllCountryListAsync(bool isDefault)
        {
            var query = await _regionalRepository.GetListAsync(c => c.ParentId == null || c.ParentId == Guid.Empty);
            if (isDefault)
            {
                CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
                query = query.Where(c => c.TwoLetterIsoCode == currentCulture.Name).ToList();
            }
            return ObjectMapper.Map<List<CountryRegion>, List<CountryRegionDto>>(query);
        }
        #endregion

        #region 获取全部数据

        /// <summary>
        /// 获取全部数据
        /// </summary>
        /// <param name="isDefault">为True时，只查询当前地区的数据</param>
        /// <returns>返回全部</returns>
        public async Task<List<CountryRegionDto>> AllCountryListAsync(Guid parentId)
        {
            var _parentId = parentId.ToString();
            var query = await _regionalRepository.GetListAsync(c => c.ParentId == parentId || c.ParentNotes.Contains(_parentId));
            return ObjectMapper.Map<List<CountryRegion>, List<CountryRegionDto>>(query);
        }
        #endregion


        #region 删除国家/地区

        /// <summary>
        /// 删除国家/地区
        /// </summary>
        /// <param name="input">国家ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteAsync(Guid input)
        {
            if (input == Guid.Empty)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }

            await _regionalRepository.DeleteAsync(input);

            return true;
        }
        #endregion

        #region  按ID获取国家信息

        /// <summary>
        /// 按ID获取国家信息
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>返回对应数据</returns>
        public async Task<CountryRegionDto> GetAsync(Guid input)
        {
            if (input == Guid.Empty)
            {
                return null;
            }

            var data = await _regionalRepository.GetAsync(input);
            return ObjectMapper.Map<CountryRegion, CountryRegionDto>(data);
        }
        #endregion

        #region 按标识符获取国家

        /// <summary>
        /// 按标识符获取国家
        /// </summary>
        /// <param name="countryIds">国家ID数组</param>
        /// <returns>国家信息列表</returns>
        public async Task<List<CountryRegionDto>> GetCountriesByIdsAsync(Guid[] countryIds)
        {
            if (countryIds == null || countryIds.Length == 0)
            {
                return new List<CountryRegionDto>();
            }

            var data = await _regionalRepository.GetCountriesByIdsAsync(countryIds);
            return ObjectMapper.Map<List<CountryRegion>, List<CountryRegionDto>>(data);
        }
        #endregion

        #region 插入国家/地区

        /// <summary>
        /// 插入国家/地区
        /// </summary>
        /// <param name="input">国家信息</param>
        /// <returns>返回国家信息</returns>
        public async Task<Guid> CreateAsync(CreateCountryRegionDto input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }
            var model = ObjectMapper.Map<CreateCountryRegionDto, CountryRegion>(input);
            var result = await _regionalRepository.InsertAsync(model);
            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 更新国家/地区

        /// <summary>
        /// 更新国家/地区
        /// </summary>
        /// <param name="input">国家信息</param>
        /// <returns>返回国家信息</returns>
        public  async Task<bool> UpdateAsync(CountryRegionDto input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }
            try
            {
                var model = ObjectMapper.Map<CountryRegionDto, CountryRegion>(input);
                await _regionalRepository.UpdateAsync(model);

                return true;
            }
            catch
            {
                return false;
            }
           

        }
        #endregion

        #region 通过缩写获取地区信息

        /// <summary>
        /// 通过缩写获取地区信息
        /// </summary>
        /// <param name="abbreviation">地区缩写</param>
        /// <param name="countryId">国家标识符；传递null以加载状态，而不考虑国家</param>
        /// <returns>省的信息</returns>
        public async Task<CountryRegionDto> GetRegionalByAbbreviationAsync(string abbreviation)
        {
            if (string.IsNullOrEmpty(abbreviation))
            {
                return null;
            }

            var data =await _regionalRepository.GetRegionalByAbbreviationAsync(abbreviation);

            return ObjectMapper.Map<CountryRegion, CountryRegionDto>(data);
        }
        #endregion

        #region  按地区标识符获取地区集合

        /// <summary>
        /// 按地区标识符获取地区集合
        /// </summary>
        /// <param name="countryId">国家ID</param>
        /// <param name="showHidden">指示是否显示隐藏记录的值</param>
        /// <returns>省份信息</returns>
        public async Task<List<CountryRegionDto>> GetRegionalByCountryIdAsync(Guid countryId, bool showHidden = false)
        {

            var data = await _regionalRepository.GetRegionalByCountryIdAsync(countryId, showHidden);

            return ObjectMapper.Map<List<CountryRegion>, List<CountryRegionDto>>(data);
        }
        #endregion

        #region 根据ID获取地区名
        public async Task<string> GetNameByIdAsync(Guid id)
        {
            return await _regionalRepository.GetNameByIdAsync(id);
        }
        #endregion

        #region 获取地区全名
        public async Task<string> GetAreaFullName(Guid ararId)
        {
            return "";
        }
        #endregion

        #region 通过两个字母的ISO代码获取国家

        /// <summary>
        /// 通过两个字母的ISO代码获取国家
        /// </summary>
        /// <param name="twoLetterIsoCode">国家两字母ISO代码</param>
        /// <returns>国家信息</returns>
        public async Task<CountryRegionDto> GetCountryByTwoLetterIsoCodeAsync(string twoLetterIsoCode)
        {
            if (string.IsNullOrEmpty(twoLetterIsoCode))
            {
                return null;
            }

            var data = await _regionalRepository.GetCountryByTwoLetterIsoCodeAsync(twoLetterIsoCode);

            return ObjectMapper.Map<CountryRegion, CountryRegionDto>(data);
        }
        #endregion

        #region 通过三个字母的ISO代码获取国家

        /// <summary>
        /// 通过三个字母的ISO代码获取国家
        /// </summary>
        /// <param name="threeLetterIsoCode">国家三字母ISO代码</param>
        /// <returns>国家信息</returns>
        public async Task<CountryRegionDto> GetCountryByThreeLetterIsoCodeAsync(string threeLetterIsoCode)
        {
            if (string.IsNullOrEmpty(threeLetterIsoCode))
            {
                return null;
            }

            var data = await _regionalRepository.GetCountryByThreeLetterIsoCodeAsync(threeLetterIsoCode);

            return ObjectMapper.Map<CountryRegion, CountryRegionDto>(data);
        }
        #endregion

        #endregion
    }
}
