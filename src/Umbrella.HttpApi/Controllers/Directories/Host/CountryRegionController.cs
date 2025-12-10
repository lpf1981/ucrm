using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq.Dynamic.Core.Tokenizer;
using System.Threading.Tasks;
using Umbrella.Directories;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;

namespace Umbrella.Controllers.Directories.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/directories/[controller]/[action]")]
    public class CountryRegionController : UmbrellaController
    {
        #region Fileds
        protected ICountryRegionAppService _countryRegionAppService;
        private readonly IDataFilter _dataFilter;
        #endregion

        #region Constructor
        public CountryRegionController(ICountryRegionAppService countryRegionAppService, IDataFilter dataFilter)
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

        #region 删除国家/地区

        /// <summary>
        /// 删除国家/地区
        /// </summary>
        /// <param name="input">国家ID</param>
        /// <returns>无返回值</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync(Guid input)
        {
            try
            {
                if (input == Guid.Empty)
                {
                    return Result<bool>.Error(L[string.Empty]);
                }

                await _countryRegionAppService.DeleteAsync(input);

                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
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
            if (input == Guid.Empty)
            {
                return Result<CountryRegionDto>.Error(L[string.Empty]);
            }

            var data = await _countryRegionAppService.GetAsync(input);
            return Result<CountryRegionDto>.Success(data);
        }
        #endregion

        #region 插入国家/地区

        /// <summary>
        /// 插入国家/地区
        /// </summary>
        /// <param name="input">国家信息</param>
        /// <returns>返回国家信息</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync(CreateCountryRegionDto input)
        {
            if (input == null)
            {
                return Result<Guid>.Error(L[string.Empty]);
            }
            var result = await _countryRegionAppService.CreateAsync(input);
            return Result<Guid>.Success(result);
        }
        #endregion

        #region 更新国家/地区

        /// <summary>
        /// 更新国家/地区
        /// </summary>
        /// <param name="input">国家信息</param>
        /// <returns>返回国家信息</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync(CountryRegionDto input)
        {
            if (input == null)
            {
                return Result<bool>.Error(L[string.Empty]);
            }

            var result = await _countryRegionAppService.UpdateAsync(input);

            return Result<bool>.Success(result);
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
    }
}
