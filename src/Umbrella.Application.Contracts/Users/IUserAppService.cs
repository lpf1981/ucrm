using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Account;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Identity;

namespace Umbrella.Users
{
    public interface IUserAppService : IApplicationService
    {
        /// <summary>
        /// 分页查询用户
        /// </summary>
        Task<PagedResultDto<IdentityUserDto>> GetPagedListAsync(PagedUserDto input);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        Task<List<UserSimpleDto>> GetListAsync();

        /// <summary>
        /// 用户导出列表
        /// </summary>
        Task<byte[]> ExportAsync(PagedUserDto input);

        /// <summary>
        /// 新增用户
        /// </summary>
        Task<IdentityUserDto> CreateAsync(IdentityUserCreateDto input);

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<IdentityUserDto> GetAsync(Guid input);

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="mobile">电话</param>
        /// <returns></returns>
        Task<IdentityUserDto> GetByMobileAsync(string mobile);

        /// <summary>
        /// 根据昵称获取用户列表
        /// </summary>
        /// <param name="nickName"></param>
        /// <returns></returns>
        Task<List<IdentityUserDto>> GetUserListByNickname(string nickName);

        /// <summary>
        /// 更新用户
        /// </summary>
        Task<IdentityUserDto> UpdateAsync(IdentityUserDto input);

        /// <summary>
        /// 删除用户
        /// </summary>
        Task<bool> DeleteAsync(Guid input);

        /// <summary>
        /// 获取用户角色信息
        /// </summary>
        Task<List<IdentityRoleDto>> GetRoleByUserIdAsync(Guid input);

        /// <summary>
        /// 修改密码
        /// </summary>
        Task<bool> ChangePasswordAsync(ChangePasswordInput input);

        /// <summary>
        /// 锁定用户
        /// </summary>
        Task<bool> LockAsync(LockUserDto input);

        /// <summary>
        /// 获取一个值，该值指示客户是否为来宾
        /// </summary>
        /// <param name="userId">用户Id</param>
        /// <param name="onlyActiveCustomerRoles">一个值，该值指示我们是否只应查看活动客户角色</param>
        /// <returns>Result</returns>
        Task<bool> IsGuestAsync(Guid userId, bool onlyActiveCustomerRoles = true);

        /// <summary>
        /// 是否是管理员
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleName"></param>
        /// <param name="onlyActiveCustomerRoles"></param>
        /// <returns></returns>
        Task<bool> IsAdminAsync(Guid userId, string roleName, bool onlyActiveCustomerRoles);

        /// <summary>
        /// 获取一个值，该值指示客户是否处于特定的客户角色中
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="normalizedName">用户角色名</param>
        /// <param name="onlyActiveCustomerRoles">是否只应查看活动客户角色</param>
        /// <returns>Result</returns>
        Task<bool> IsInCustomerRoleAsync(Guid userId, string normalizedName, bool onlyActiveCustomerRoles = true);

        /// <summary>
        /// 获取客户角色的列表(不查询层级映射)
        /// </summary>
        /// <param name="userId">用户Id</param>
        /// <param name="showHidden">指示是否加载隐藏记录的值</param>
        /// <returns>Result</returns>
        Task<List<IdentityRoleDto>> GetCustomerRolesAsync(Guid userId, bool showHidden = false);

        /// <summary>
        /// 删除客户角色映射
        /// </summary>
        /// <param name="customer">用户Id</param>
        /// <param name="role">用户组Id</param>
        /// <returns>无返回值</returns>
        Task RemoveCustomerRoleMappingAsync(Guid userId, Guid role);

        /// <summary>
        /// 添加客户角色映射
        /// </summary>
        /// <param name="roleMapping">客户角色映射</param>
        /// <returns>无返回值</returns>
        Task AddCustomerRoleMappingAsync(IdentityRoleDto roleMapping);

        /// <summary>
        /// 获取所有的用户组
        /// </summary>
        /// <returns>返回组列表</returns>
        Task<ListResultDto<IdentityRoleDto>> GetRolesAsync();

        /// <summary>
        /// 用户是否已注册
        /// </summary>
        /// <param name="customer">用户数据</param>
        /// <param name="onlyPhoneNumber">仅电话</param>
        /// <param name="onlyEmailAddress">仅邮箱</param>
        /// <returns>成功返回True,否则False</returns>
        Task<bool> IsRegisteredAsync(IdentityUserDto customer, bool onlyPhoneNumber = false, bool onlyEmailAddress = false);

        /// <summary>
        /// 重置校验所需的数据
        /// </summary>
        /// <param name="customer">客户</param>
        /// <param name="storeId">店铺ID</param>
        /// <param name="clearCouponCodes">是否清除优惠券代码的值</param>
        /// <param name="clearCheckoutAttributes">是否清除选定的签出属性</param>
        /// <param name="clearRewardPoints">是否清除“使用奖励积分”标志的值</param>
        /// <param name="clearShippingMethod">是否清除所选装运方法的值</param>
        /// <param name="clearPaymentMethod">是否清除所选付款方式的值</param>
        /// <returns>异步操作的任务</returns>
        Task ResetCheckoutDataAsync(
            IdentityUserDto customer,
            Guid storeId,
            bool clearCouponCodes = false,
            bool clearCheckoutAttributes = false,
            bool clearRewardPoints = true,
            bool clearShippingMethod = true,
            bool clearPaymentMethod = true);

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<IdentityUserDto>> GetListAsync(List<Guid> ids);

        /// <summary>
        /// 校验用户们是否有效。如下情况，视为无效：
        /// 1. 用户编号不存在
        /// 2. 用户被禁用
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task ValidateUserListAsync(List<Guid> ids);

        /// <summary>
        /// 根据用户名获取用户信息
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        Task<IdentityUserDto> FindByNameAsync(string name);

        /// <summary>
        /// 重置用户密码
        /// </summary>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        Task ResetTenantAdminPassword(Guid tenantId);

    }
}
