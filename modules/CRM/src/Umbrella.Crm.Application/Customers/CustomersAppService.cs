using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Sales;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace Umbrella.Crm.Customers.Services
{
    /// <summary>
    /// 客户业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class CustomersAppService : UmbrellaCrmAppService, ICustomersAppService
    {
        #region Fields

        /// <summary>
        /// 项目模块
        /// </summary>
        private readonly ICustomerInfoRepository _customerInfoRepository;
        private readonly ICustomerSharedRepository _customerSharedRepository;
        private readonly ISalesOpportunitiesRepository _salesOpportunitiesRepository;
        private readonly IApplySalesOpportunitiesRepository _applySalesOpportunitiesRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="customerInfoRepository">用户信息</param>
        /// <param name="customerSharedRepository">用户共享信息</param>
        /// <param name="salesOpportunitiesRepository">销售机会</param>
        /// <param name="applySalesOpportunitiesRepository">申请销售机会</param>
        public CustomersAppService(
            ICustomerInfoRepository customerInfoRepository,
            ICustomerSharedRepository customerSharedRepository,
            ISalesOpportunitiesRepository salesOpportunitiesRepository,
            IApplySalesOpportunitiesRepository applySalesOpportunitiesRepository)
        {
            _customerInfoRepository = customerInfoRepository;
            _customerSharedRepository = customerSharedRepository;
            _salesOpportunitiesRepository = salesOpportunitiesRepository;
            _applySalesOpportunitiesRepository = applySalesOpportunitiesRepository;
        }
        #endregion

        #region Methods

        #region 按条件查询用户下面可以访问的信息

        /// <summary>
        /// 按条件查询用户下面可以访问的信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<PagedResultDto<CustomerInfoDto>> GetPagedListAsync(PagedCustomerInfoDto input)
        {
            var result = await _customerInfoRepository.GetPagedListAsync(input.Keyword, input.UserId, input.MinCreditRating, input.MaxCreditRating, input.SceneType, input.UserId, input.Mobile, input.IndustryId, input.Level, input.Source, input.Ids, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            // 分页
            var list = ObjectMapper.Map<List<CustomerInfo>, List<CustomerInfoDto>>(result.Items);

            return new PagedResultDto<CustomerInfoDto>(result.TotalCount, list);

        }
        #endregion

        #region 创建客户信息

        /// <summary>
        /// 创建客户信息
        /// </summary>
        /// <param name="input">要添加的客户信息</param>
        /// <returns>返回添加后的数据</returns>
        public async Task<Guid> CreateAsync(CreateCustomerInfoDto input)
        {
            // 不允许插入重复数据
            if (await _customerInfoRepository.IsExist(input.CustomerName, input.Mobile))
            {
                throw new UserFriendlyException(string.Empty);
            }

            var data = ObjectMapper.Map<CreateCustomerInfoDto, CustomerInfo>(input);
            data.TenantId = CurrentTenant.Id;
            if (string.IsNullOrEmpty(data.CustomerSN))
            {
                data.CustomerSN = DateTime.Now.ToString();
            }
            var result = await _customerInfoRepository.InsertAsync(data);

            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 获取信息

        /// <summary>
        /// 获取信息
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回获取数据</returns>
        public async Task<CustomerInfoDto> GetAsync(Guid id)
        {
            var result = await _customerInfoRepository.GetAsync(id);
            return ObjectMapper.Map<CustomerInfo, CustomerInfoDto>(result);
        }
        #endregion

        #region 获取列表

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<CustomerInfoDto>> GetListAsync(List<Guid> ids)
        {

            var result = await _customerInfoRepository.GetListAsync(c => ids.Contains(c.Id));
            return ObjectMapper.Map<List<CustomerInfo>, List<CustomerInfoDto>>(result);

        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>成功返回True，否则False</returns>
        public async Task<bool> UpdateAsync(CustomerInfoDto input)
        {
            var entity = await _customerInfoRepository.GetAsync(input.Id);

            ObjectMapper.Map(input, entity);
            var result = await _customerInfoRepository.UpdateAsync(entity);

            return true;
        }
        #endregion

        #region 删除共享客户

        /// <summary>
        /// 删除共享客户
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                await _customerSharedRepository.DeleteAsync(id);
                return true;
            }
            catch
            {
                return false;
            }

        }
        #endregion

        #region 是否存在

        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="customerName">客户名</param>
        /// <param name="mobilePhone">电话号码</param>
        /// <returns>存在返回True，否则False</returns>
        public async Task<bool> IsExist(string customerName, string mobilePhone)
        {
            return await _customerInfoRepository.IsExist(customerName, mobilePhone);
        }
        #endregion

        #region 是否存在

        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="customerName">客户名</param>
        /// <param name="mobilePhone">电话号码</param>
        /// <returns>存在返回True，否则False</returns>
        public async Task<bool> IsExist(Guid id)
        {
            return await _customerInfoRepository.AnyAsync(c => c.Id == id);
        }
        #endregion

        #region 共享客户

        /// <summary>
        /// 共享客户
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <param name="user">用户列表</param>
        /// <returns>无返回值</returns>
        public async Task SharedCustomer(List<CustomerInfoDto> customer, List<IdentityUser> user)
        {
            var list = ObjectMapper.Map<List<CustomerInfoDto>, List<CustomerInfo>>(customer);
            await _customerSharedRepository.SharedCustomer(list, user);
        }
        #endregion

        #region 转移客户

        /// <summary>
        /// 转移客户
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <param name="userId">用户ID</param>
        /// <returns>无返回值</returns>
        public async Task TransferCustomer(List<CustomerInfoDto> customer, Guid userId)
        {
            var list = ObjectMapper.Map<List<CustomerInfoDto>, List<CustomerInfo>>(customer);
            await _customerInfoRepository.TransferCustomer(list, userId);
        }
        #endregion

        #region 取消共享客户

        /// <summary>
        /// 取消共享客户
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <returns>无返回值</returns>
        public async Task UnSharedCustomer(List<CustomerInfoDto> customer)
        {
            var list = ObjectMapper.Map<List<CustomerInfoDto>, List<CustomerInfo>>(customer);
            await _customerSharedRepository.UnSharedCustomer(list);
        }
        #endregion

        #region 是否存在共享用户

        /// <summary>
        /// 是否存在共享用户
        /// </summary>
        /// <param name="customerId">客户id</param>
        /// <param name="userId">用户ID</param>
        /// <returns>存在返回True,否则False</returns>
        public async Task<bool> IsExistShared(Guid customerId, Guid userId)
        {
            return await _customerSharedRepository.IsExist(customerId, userId);
        }
        #endregion

        #region 生成客户信息

        /// <summary>
        /// 生成客户信息
        /// </summary>
        /// <param name="input">要添加的数据</param>
        /// <param name="opportunityId">操作记录ID</param>
        /// <returns>返回添加后的数据</returns>
        public async Task<CustomerInfoDto> GenerateCustomer(CreateCustomerInfoDto input, Guid opportunityId)
        {
            var model = ObjectMapper.Map<CreateCustomerInfoDto, CustomerInfo>(input);

            var result = new CustomerInfo();
            if (model.Id != Guid.Empty)
            {
                result = await _customerInfoRepository.UpdateAsync(model);
            }
            else
            {
                result = await _customerInfoRepository.InsertAsync(model);
            }
            var opportunity = await _salesOpportunitiesRepository.GetAsync(opportunityId);

            // 生成后更改状态
            opportunity.CustomerId = result.Id;
            opportunity.State = (int)CrmStatusTypes.Market;
            await _salesOpportunitiesRepository.UpdateAsync(opportunity);

            // 更新对应的所有申请数据
            var list = await _applySalesOpportunitiesRepository.GetByOpportunitiesId(opportunityId, null);
            foreach (var m in list)
            {
                if (m.ApplyerID != CurrentUser.Id.Value)
                {
                    m.State = (int)CrmStatusTypes.Invalid;
                    m.ProcessResult = L[string.Empty];
                }
                else
                {
                    // 生成
                    m.State = (int)CrmStatusTypes.Market;
                    m.ProcessResult = L[string.Empty];
                }

                m.ProcessingTime = DateTime.Now;
                m.ProcessingId = CurrentUser.Id.Value;
                await _applySalesOpportunitiesRepository.UpdateAsync(m);
            }

            return ObjectMapper.Map<CustomerInfo, CustomerInfoDto>(result);
        }
        #endregion

        #region 进入公海客户提醒的客户列表

        /// <summary>
        /// 进入公海客户提醒的客户列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<PagedResultDto<CustomerInfoDto>> GetPutPoolRemindCustomerPage(PagedCustomerInfoDto input)
        {
            var result = await _customerInfoRepository.GetPutPoolRemindCustomerPage(input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            // 分页
            var list = ObjectMapper.Map<List<CustomerInfo>, List<CustomerInfoDto>>(result.Items);

            return new PagedResultDto<CustomerInfoDto>(result.TotalCount, list);
        }
        #endregion

        #region 进入公海客户的数量

        /// <summary>
        /// 进入公海客户的数量
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<int> GetPutPoolRemindCustomerCount()
        {
            var result = await _customerInfoRepository.PutPoolRemindCustomerCount();

            return result;
        }
        #endregion

        #region 获得今日需联系客户数量

        /// <summary>
        /// 获得今日需联系客户数量
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回数量</returns>
        public async Task<int> TodayContactCount(Guid userId)
        {
            var result = await _customerInfoRepository.TodayContactCount(userId);
            return result;
        }
        #endregion

        #region 判断插入数据量是否超出了限制

        /// <summary>
        /// 判断插入数据量是否超出了限制
        /// </summary>
        /// <param name="tenantId">租户ID</param>
        /// <param name="newCount">要插入的数量</param>
        /// <returns>超出返回:true,否则:false</returns>
        public async Task<bool> ValidateCustomerExceedOwnerLimit(Guid tenantId, int newCount)
        {
            return await _customerInfoRepository.ValidateCustomerExceedOwnerLimit(CurrentTenant.Id.Value, newCount);
        }
        #endregion

        #region 跟新客户的跟进记录

        /// <summary>
        /// 跟新客户的跟进记录
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="contactNextTime">下一次跟进时间</param>
        /// <param name="contactLastContent">下一次需要跟进的内容</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task UpdateCustomerFollowUp(Guid id, DateTime contactNextTime, string contactLastContent)
        {
            // 1.1 校验存在
            var customer = await _customerInfoRepository.GetAsync(id);
            if (customer == null)
            {
                throw new UserFriendlyException(string.Empty);
            }

            // 2. 更新客户的跟进信息
            customer.ContactNextTime = contactNextTime;
            customer.ContactLastTime = DateTime.Now;
            customer.ContactLastContent = contactLastContent;
            await _customerInfoRepository.UpdateAsync(customer);
        }
        #endregion

        #region 校验客户是否被引用

        /// <summary>
        /// 校验客户是否被引用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回数量</returns>
        public async Task<int> GetCountByFollow(Guid userId)
        {
            return await _customerInfoRepository.GetCountByFollow(userId);
        }
        #endregion

        #endregion
    }
}
