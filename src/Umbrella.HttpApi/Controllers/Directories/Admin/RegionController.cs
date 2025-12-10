using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Directories;
using Umbrella.Models.Directories;
using Volo.Abp;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;

namespace Umbrella.Controllers.Directories.Admin
{
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/directories/[controller]/[action]")]
    public class RegionController : UmbrellaController
    {
        #region Fileds
        protected ICountryRegionAppService _countryRegionAppService;
        private readonly IDataFilter _dataFilter;
        #endregion

        #region Constructor
        public RegionController(ICountryRegionAppService countryRegionAppService, IDataFilter dataFilter)
        {
            LocalizationResource = typeof(AccountResource);

            _countryRegionAppService = countryRegionAppService;
            _dataFilter = dataFilter;
        }
        #endregion

        #region Methods

        #region 分页获取国家信息

        /// <summary>
        /// 分页获取国家信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<CountryRegionDto>>> GetPagedListAsync(PagedCountryRegionDto input)
        {
            try
            {
                var result = await _countryRegionAppService.GetPagedListAsync(input);

                return Result<PagedResultDto<CountryRegionDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<CountryRegionDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region  按ID获取国家信息

        /// <summary>
        /// 按ID获取国家信息
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>返回对应数据</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<CountryRegionDto>> GetAsync(Guid input)
        {
            try
            {
                if (input == Guid.Empty)
                {
                    return Result<CountryRegionDto>.Error(L["System:Region:NoData"]);
                }

                var data = await _countryRegionAppService.GetAsync(input);
                return Result<CountryRegionDto>.Success(data);
            }
            catch (Exception ex)
            {
                return Result<CountryRegionDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得地区树

        /// <summary>
        /// 获得地区树
        /// </summary>
        /// <returns></returns>
        /// <exception cref="UserFriendlyException"></exception>
        [HttpGet]
        [ActionName("get-tree")]
        public async Task<Result<List<AreaNodeVO>>> GetAreaTree()
        {
            var area = await _countryRegionAppService.GetCountryByTwoLetterIsoCodeAsync("CN");
            //return new List<AreaNodeVO>() { new AreaNodeVO { Id = new Guid(), Name = "湖南", Children = null } };
            if (area == null)
            {
                return Result<List<AreaNodeVO>>.Error(L["System:Region:NoData"]);
            }
            var allRegions = await _countryRegionAppService.AllCountryListAsync(area.Id);
            var areaTree = BuildAreaTree(allRegions, area.Id);

            return Result<List<AreaNodeVO>>.Success(areaTree);
        }

        #endregion

        #region 获得 IP 对应的地区名

        /// <summary>
        /// 获得 IP 对应的地区名
        /// </summary>
        /// <param name="ip"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-by-ip")]
        public async Task<string> GetAreaByIp([FromQuery] string ip)
        {
            return "";
        }
        #endregion

        #endregion

        #region Uitlity
        private List<AreaNodeVO> BuildAreaTree(List<CountryRegionDto> regions, Guid parentId)
        {
            return regions
                .Where(r => r.ParentId == parentId)
                .Select(r => new AreaNodeVO
                {
                    Id = r.Id,
                    Name = r.Name,
                    Children = BuildAreaTree(regions, r.Id)
                })
                .ToList();
        }
        #endregion
    }
}
