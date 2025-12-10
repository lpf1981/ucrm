using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Systems;
using Umbrella.Users;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.System
{
    public class CustomerConfigAppService : UmbrellaCrmAppService, ICustomerConfigAppService
    {
        #region Fields

        private readonly ICustomerConfigRepository _customerConfigRepository;
        private readonly IOrganizationUnitAppService _organizationUnitAppService;
        private readonly IUserAppService _userAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="applySalesOpportunitiesRepository">机会申请模块</param>
        /// <param name="repository">项目</param>
        public CustomerConfigAppService(
            ICustomerConfigRepository customerConfigRepository,
            IOrganizationUnitAppService organizationUnitAppService,
            IUserAppService userAppService)
        {
            _customerConfigRepository = customerConfigRepository;
            _organizationUnitAppService = organizationUnitAppService;
            _userAppService = userAppService;
        }
        #endregion

        #region Methods

        #region 创建客户限制配置

        /// <summary>
        /// 创建客户限制配置
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<Guid> CreateAsync(CreateCustomerConfigDto input)
        {
            await ValidateUserAndDeptAsync(input.UserIds, input.DeptIds);

            var config = ObjectMapper.Map<CreateCustomerConfigDto, CustomerConfig>(input);
            config.TenantId = CurrentTenant.Id;
            var result = await _customerConfigRepository.InsertAsync(config);

            return result.Id;
        }
        #endregion

        #region 更新客户限制配置

        /// <summary>
        /// 更新客户限制配置
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(CustomerConfigDto input)
        {
            var existing = await ValidateExistsAsync(input.Id);
            await ValidateUserAndDeptAsync(input.UserIds, input.DeptIds);

            var updated = ObjectMapper.Map<CustomerConfigDto, CustomerConfig>(input);
            var result = await _customerConfigRepository.UpdateAsync(updated);

            return result != null;
        }
        #endregion

        #region 删除客户限制配置

        /// <summary>
        /// 删除客户限制配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            var existing = await ValidateExistsAsync(id);
            await _customerConfigRepository.DeleteAsync(id);
            return true;
        }
        #endregion

        #region 获得客户限制配置

        /// <summary>
        /// 获得客户限制配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CustomerConfigDto> GetAsync(Guid id)
        {
            var result = await _customerConfigRepository.GetAsync(id);
            return ObjectMapper.Map<CustomerConfig, CustomerConfigDto>(result);
        }
        #endregion

        #region 获得客户限制配置分页

        /// <summary>
        /// 获得客户限制配置分页
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<PagedResultDto<CustomerConfigDto>> GetPagedListAsync(PagedCustomerConfigDto input)
        {
            var result = await _customerConfigRepository.GetPagedListAsync(input.DataType, input.SkipCount,input.MaxResultCount,"",true);

            var list = ObjectMapper.Map<List<CustomerConfig>, List<CustomerConfigDto>>(result.Items);

            return new PagedResultDto<CustomerConfigDto>(result.TotalCount, list);
        }
        #endregion

        #region
        public async Task<List<CustomerConfigDto>> GetCustomerLimitConfigListByUserIdAsync(int type, Guid userId)
        {
            //var user = await _tenantAppService.GetAsync(userId);
            //if (user == null) throw new Exception($"用户({userId})不存在");

            var result = await _customerConfigRepository.GetListAsync(c => c.DataType == type && c.UserIds.Contains(userId.ToString()) && c.DeptIds.Contains(""));

            return ObjectMapper.Map<List<CustomerConfig>, List<CustomerConfigDto>>(result);
        }
        #endregion

        #region 获取精简数据

        /// <summary>
        /// 获取精简数据
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<List<CustomerConfigSimpleVO>> GetSimpleListAsync(Guid userId)
        {
            var list = await _customerConfigRepository.GetSimpleListAsync(userId, null, null);
            return list;
        }
        #endregion

        #endregion

        #region Unlity
        #region
        private async Task<CustomerConfig> ValidateExistsAsync(Guid id)
        {
            var result =await _customerConfigRepository.FirstOrDefaultAsync(c=>c.Id ==id);
            if (result == null)
            {
                throw new Exception("CUSTOMER_LIMIT_CONFIG_NOT_EXISTS");
            }
            return result;
        }

        #endregion

        #region
        private async Task ValidateUserAndDeptAsync(List<Guid> userIds, List<Guid> deptIds)
        {
            await _organizationUnitAppService.ValidateDeptListAsync(deptIds);
            await _userAppService.ValidateUserListAsync(userIds);
        }


        #endregion

        #endregion
    }
}
