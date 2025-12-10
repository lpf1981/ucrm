using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Crm.Settings;

namespace Umbrella.Crm.Controllers.System.Admin
{
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class ConfigController : UmbrellaCrmController
    {
        #region Fields
        private readonly ICrmSettingAppService _crmSettingAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settingManager">设置管理</param>
        public ConfigController(ICrmSettingAppService crmSettingAppService)
        {
            _crmSettingAppService = crmSettingAppService;
        }
        #endregion

        #region Method

        #region
        [HttpGet]
        [ActionName("get-customer-config")]
        public async Task<Result<CustomerSettings>> GetCustomerConfig()
        {
            try
            {
                var st = await _crmSettingAppService.GetCustomerAsync();
                return Result<CustomerSettings>.Success(st);
            }
            catch (Exception ex)
            {
                return Result<CustomerSettings>.Error(ex.Message);
            }
        }
        #endregion

        #region
        /// <summary>
        /// 更新客户公海规则设置
        /// </summary>
        /// <param name="input">更新的数据</param>
        /// <returns>伍返回值</returns>
        [HttpPut]
        [ActionName("save-customer-config")]
        public async Task<Result<bool>> SetCustomerConfig([FromBody] CustomerSettings input)
        {
            try
            {
                var result = await _crmSettingAppService.SetCustomerAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region
        [HttpGet]
        [ActionName("get-contract-config")]
        public async Task<Result<ContractSettins>> GetContractConfig()
        {
            try
            {
                var result = await _crmSettingAppService.GetContractAsync();
                return Result<ContractSettins>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<ContractSettins>.Error(ex.Message);
            }
        }
        #endregion

        #region
        /// <summary>
        /// 更新客户公海规则设置
        /// </summary>
        /// <param name="input">更新的数据</param>
        /// <returns>伍返回值</returns>
        [HttpPut]
        [ActionName("save-contract-config")]
        public async Task<Result<bool>> SetContractConfig([FromBody] ContractSettins input)
        {
            try
            {
                var st = await _crmSettingAppService.SetContractAsync(input);
                return Result<bool>.Success(st);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #endregion
    }
}
