using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Models.Users.Admin;
using Umbrella.Users;
using Volo.Abp;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Users.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/users/[controller]/[action]")]
    [Authorize]
    public class TenantPackageController : UmbrellaController
    {
        #region Fileds
        protected ITenantPackageAppService _tenantPackageAppService;
        #endregion

        #region Constructor
        public TenantPackageController(
             ITenantPackageAppService tenantPackageAppService)
        {
            LocalizationResource = typeof(AccountResource);

            _tenantPackageAppService = tenantPackageAppService;
        }
        #endregion

        #region Methods

        #region 分页查询租户套餐

        /// <summary>
        /// 分页查询租户套餐
        /// </summary>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<TenantPackageDto>>> GetPagedListAsync([FromQuery] PagedTenantPackageVO input)
        {
            PagedTenantPackageDto paged = new PagedTenantPackageDto();
            paged.MaxResultCount = input.PageSize;
            paged.SkipCount = (input.PageNo - 1) * input.PageSize;
            paged.Name = input.Name;
            paged.Status = input.Status;
            paged.StartTime = input.CreateTime != null ? input.CreateTime[0] : null;
            paged.EndTime = input.CreateTime != null && input.CreateTime.Count() > 1 ? input.CreateTime[1] : null;
            var list = await _tenantPackageAppService.GetPagedListAsync(paged);

            return Result<PagedResultDto<TenantPackageDto>>.Success(list);
        }
        #endregion

        #region 添加租户套餐
        /// <summary>
        /// 添加租户套餐
        /// </summary>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateTenantPackageDto input)
        {
            try
            {
                var result = await _tenantPackageAppService.InstallAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }

        }
        #endregion

        #region 更新租户套餐
        /// <summary>
        /// 更新租户套餐
        /// </summary>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] TenantPackageDto input)
        {
            var result = await _tenantPackageAppService.UpdateAsync(input);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 删除租户套餐
        /// <summary>
        /// 删除租户套餐
        /// </summary>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            var result = await _tenantPackageAppService.DeleteAsync(id);

            return Result<bool>.Success(result);
        }
        #endregion

        #region 获取租户套餐
        /// <summary>
        /// 获取租户套餐
        /// </summary>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<TenantPackageDto>> GetAsync([FromQuery] Guid id)
        {
            var result = await _tenantPackageAppService.GetAsync(id);
            return Result<TenantPackageDto>.Success(result);
        }
        #endregion

        [HttpGet]
        [ActionName("get-simple-list")]
        public async Task<Result<List<TenantPackageDto>>> Simplelist()
        {
            List<TenantPackageDto> list = new List<TenantPackageDto>();

            list = await _tenantPackageAppService.GetTenantPackageListByStatus((int)CommonStatusTypes.Enable);
            return Result<List<TenantPackageDto>>.Success(list);
        }
        #endregion
    }
}
