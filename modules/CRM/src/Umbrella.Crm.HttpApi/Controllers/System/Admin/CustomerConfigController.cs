using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Umbrella.Systems;
using System.Linq;
using Volo.Abp.Application.Dtos;
using Umbrella.Crm.Models.System;
using Umbrella.Crm.System;

namespace Umbrella.Crm.Controllers.System.Admin
{
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class CustomerConfigController : UmbrellaCrmController
    {
        #region Fields
        private ICustomerConfigAppService _customerConfigService;
        private ICustomersAppService _customersAppService;
        private IOrganizationUnitAppService _organizationUnitAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="customerConfigService">设置管理</param>
        public CustomerConfigController(ICustomerConfigAppService customerConfigService,
            ICustomersAppService customersAppService,
            IOrganizationUnitAppService organizationUnitAppService)
        {
            _customerConfigService = customerConfigService;
            _customersAppService = customersAppService;
            _organizationUnitAppService = organizationUnitAppService;
        }
        #endregion

        #region Methods

        #region 创建客户限制配置
        /// <summary>
        /// 创建客户限制配置
        /// </summary>
        /// <param name="input">创建的数据</param>
        /// <returns>返回新建ID</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateCustomerConfigDto input)
        {
            try
            {
                var result = await _customerConfigService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #region 更新客户限制配置
        /// <summary>
        /// 更新客户限制配置
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] CustomerConfigDto input)
        {
            try
            {
                var result = await _customerConfigService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除客户限制配置
        /// <summary>
        /// 删除客户限制配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromBody] Guid id)
        {
            try
            {
                var result = await _customerConfigService.DeleteAsync(id);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }

        }
        #endregion

        #region 获取客户限制配置

        /// <summary>
        /// 获取客户限制配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<CustomerConfigDto>> GetAsync([FromQuery] Guid id)
        {
            try
            {
                var limitConfig = await _customerConfigService.GetAsync(id);
                // 获取用户和部门信息
                var userDict = (await _customersAppService.GetListAsync(limitConfig.UserIds)).ToDictionary(c => c.Id);
                var deptDict = (await _organizationUnitAppService.GetListAsync(limitConfig.DeptIds)).ToDictionary(c => c.Id);
                if (limitConfig == null)
                {
                    return Result<CustomerConfigDto>.Error("配置不存在");
                }
                // 映射为返回对象
                limitConfig.Users = limitConfig.UserIds?.Where(userDict.ContainsKey).Select(id => userDict[id]).ToList();

                limitConfig.Depts = limitConfig.DeptIds?.Where(deptDict.ContainsKey).Select(id => deptDict[id]).ToList();
                return Result<CustomerConfigDto>.Success(limitConfig);
            }
            catch (Exception ex)
            {
                return Result<CustomerConfigDto>.Error(ex.Message);
            }

        }
        #endregion

        #region 获得客户限制配置分页

        /// <summary>
        /// 获得客户限制配置分页
        /// </summary>
        /// <param name="CrmCustomerLimitConfigPageReqVO"></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<CustomerConfigDto>>> GetPagedListAsync([FromQuery] SearchCustomerConfigModel input)
        {
            try
            {
                PagedCustomerConfigDto page = new PagedCustomerConfigDto()
                {
                    DataType = input.DataType,
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                };
                var pageResult = await _customerConfigService.GetPagedListAsync(page);
                // 拼接数据
                //    Map<Long, AdminUserRespDTO> userMap = adminUserApi.getUserMap(
                //            convertSetByFlatMap(pageResult.getList(), CrmCustomerLimitConfigDO::getUserIds, Collection::stream));
                //    Map<Long, DeptRespDTO> deptMap = deptApi.getDeptMap(
                //            convertSetByFlatMap(pageResult.getList(), CrmCustomerLimitConfigDO::getDeptIds, Collection::stream));
                //    return success(BeanUtils.toBean(pageResult, CrmCustomerLimitConfigRespVO.class, configVO-> {
                //    configVO.setUsers(CollectionUtils.convertList(configVO.getUserIds(), userMap::get));
                //    configVO.setDepts(CollectionUtils.convertList(configVO.getDeptIds(), deptMap::get));
                //}));
                return Result<PagedResultDto<CustomerConfigDto>>.Success(pageResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<CustomerConfigDto>>.Error(ex.Message);
            }
        }
        #endregion

        #endregion
    }
}
