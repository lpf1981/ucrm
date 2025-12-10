using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Identity;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 客户业务接口
    /// </summary>
    public interface ICustomersAppService:IApplicationService
    {
        /// <summary>
        /// 创建数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<Guid> CreateAsync(CreateCustomerInfoDto input);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<CustomerInfoDto> GetAsync(Guid id);

        /// <summary>
        /// 根据ID数组获取列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<CustomerInfoDto>> GetListAsync(List<Guid> ids);

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<CustomerInfoDto>> GetPagedListAsync(PagedCustomerInfoDto input);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(CustomerInfoDto input);

        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="customerName">客户名</param>
        /// <param name="mobilePhone">电话号码</param>
        /// <returns>存在返回:true，否则:false</returns>
        Task<bool> IsExist(string customerName, string mobilePhone);

        /// <summary>
        /// 数据是否存在
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> IsExist(Guid id);

        /// <summary>
        /// 共享客户
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <param name="user">用户列表</param>
        /// <returns>无返回值</returns>
        Task SharedCustomer(List<CustomerInfoDto> customer, List<IdentityUser> user);

        /// <summary>
        /// 转移客户
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <param name="userId">用户ID</param>
        /// <returns>无返回值</returns>
        Task TransferCustomer(List<CustomerInfoDto> customer, Guid userId);

        /// <summary>
        /// 取消共享客户
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <returns>无返回值</returns>
        Task UnSharedCustomer(List<CustomerInfoDto> customer);

        /// <summary>
        /// 是否存在共享用户
        /// </summary>
        /// <param name="customerId">客户id</param>
        /// <param name="userId">用户ID</param>
        /// <returns>存在返回:true,否则:false</returns>
        Task<bool> IsExistShared(Guid customerId, Guid userId);

        /// <summary>
        /// 生成客户信息
        /// </summary>
        /// <param name="input">要添加的数据</param>
        /// <param name="opportunityId">操作记录ID</param>
        /// <returns>返回添加后的数据</returns>
        Task<CustomerInfoDto> GenerateCustomer(CreateCustomerInfoDto input, Guid opportunityId);

        /// <summary>
        /// 进入公海客户的客户列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        Task<PagedResultDto<CustomerInfoDto>> GetPutPoolRemindCustomerPage(PagedCustomerInfoDto input);

        /// <summary>
        /// 进入公海客户的数量
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        Task<int> GetPutPoolRemindCustomerCount();

        /// <summary>
        /// 获得今日需联系客户数量
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<int> TodayContactCount(Guid userId);

        /// <summary>
        /// 判断插入数据量是否超出了限制
        /// </summary>
        /// <param name="tenantId">租户ID</param>
        /// <param name="newCount">要插入的数量</param>
        /// <returns>允许插入返回：true，否则：false</returns>
        Task<bool> ValidateCustomerExceedOwnerLimit(Guid tenantId,int newCount);

        /// <summary>
        /// 跟新客户的跟进记录
        /// </summary>
        /// <param name="id"></param>
        /// <param name="contactNextTime"></param>
        /// <param name="contactLastContent"></param>
        /// <returns></returns>
        Task UpdateCustomerFollowUp(Guid id, DateTime contactNextTime, string contactLastContent);

        /// <summary>
        /// 获得分配给我的客户数量
        /// </summary>
        /// <param name="ownerUserId"></param>
        /// <returns></returns>
        Task<int> GetCountByFollow(Guid ownerUserId);


    }
}
