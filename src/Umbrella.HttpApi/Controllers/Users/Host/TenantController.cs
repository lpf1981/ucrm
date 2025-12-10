using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Threading.Tasks;
using Umbrella.Users;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.TenantManagement;

namespace Umbrella.Controllers.Users.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/users/[controller]/[action]")]
    public class TenantController : UmbrellaController
    {
        #region Fileds
        private readonly IVoloTenantAppService _voloTenantAppService;
        #endregion

        #region Constructor
        public TenantController(
              IVoloTenantAppService voloTenantAppService)
        {
            LocalizationResource = typeof(AccountResource);

            _voloTenantAppService = voloTenantAppService;
        }
        #endregion

        #region Methods

        #region 分页获取租户信息

        /// <summary>
        /// 分页获取租户信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        [SwaggerOperation(summary: "分页获取租户信息")]
        public async Task<Result<PagedResultDto<TenantListModel>>> GetPagedListAsync([FromQuery] PagedTenantDto input)
        {
            var result = await _voloTenantAppService.GetPagedListAsync(input);
            return Result<PagedResultDto<TenantListModel>>.Success(result);
        }
        #endregion

        #region 通过名称获取租户信息

        /// <summary>
        /// 通过名称获取租户信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-async")]
        [SwaggerOperation(summary: "通过名称获取租户信息")]
        public async Task<Result<TenantInfoDto>> GetAsync([FromQuery]Guid id)
        {
            var result = await _voloTenantAppService.GetAsync(id);
            return Result<TenantInfoDto>.Success(result);
        }
        #endregion

        #region 创建租户

        /// <summary>
        /// 创建租户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("create-async")]
        [SwaggerOperation(summary: "创建租户")]
        public async Task<Result<TenantDto>> CreateAsync([FromBody] CreateTenantDto input)
        {
            var result = await _voloTenantAppService.CreateAsync(input);

            return Result<TenantDto>.Success(result);
        }
        #endregion

        #region 更新租户

        /// <summary>
        /// 更新租户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-async")]
        [SwaggerOperation(summary: "更新租户")]
        public async Task<Result<TenantDto>> UpdateAsync([FromBody] UpdateTenantDto input)
        {
            try
            {
                using (CurrentTenant.Change(null)) // 保持Host身份，不切租户
                {
                    var result = await _voloTenantAppService.UpdateAsync(input);

                    return Result<TenantDto>.Success(result);
                }
            }
            catch (Exception ex)
            { 
                return Result<TenantDto>.Error(ex.Message);
            }

        }
        #endregion

        #region 删除租户

        /// <summary>
        /// 删除租户
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("delete-async")]
        [SwaggerOperation(summary: "删除租户")]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            var result = await _voloTenantAppService.DeleteAsync(id);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 获取租户连接字符串

        /// <summary>
        /// 获取租户连接字符串
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-connectionString")]
        [SwaggerOperation(summary: "获取租户连接字符串")]
        public async Task<Result<string>> GetDefaultConnectionStringAsync([FromBody] Guid input)
        {
            var result = await _voloTenantAppService.GetDefaultConnectionStringAsync(input);
            return Result<string>.Success(result);
        }
        #endregion

        #region 更新租户连接字符串

        /// <summary>
        /// 更新租户连接字符串
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-connectionString")]
        [SwaggerOperation(summary: "更新租户连接字符串")]
        public async Task<Result<bool>> UpdateDefaultConnectionStringAsync([FromBody] UpdateConnectionStringDto input)
        {
            var result = await _voloTenantAppService.UpdateDefaultConnectionStringAsync(input);

            return Result<bool>.Success(result);
        }
        #endregion

        #region 删除租户连接字符串
        [HttpDelete]
        [ActionName("delete-connectionString")]
        [SwaggerOperation(summary: "删除租户连接字符串")]
        public async Task<Result<bool>> DeleteDefaultConnectionStringAsync([FromBody] Guid input)
        {
            var result = await _voloTenantAppService.DeleteDefaultConnectionStringAsync(input);

            return Result<bool>.Success(result);
        }
        #endregion

        #endregion
    }
}
