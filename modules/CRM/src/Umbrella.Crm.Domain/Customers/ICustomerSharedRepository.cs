using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 客户共享仓储
    /// </summary>
    public interface ICustomerSharedRepository : IRepository<CustomerShared, Guid>
    {
        /// <summary>
        /// 共享客户
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <param name="user">用户列表</param>
        /// <returns>无返回值</returns>
        Task SharedCustomer(List<CustomerInfo> customer, List<IdentityUser> user);

        /// <summary>
        /// 取消共享客户
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <returns>无返回值</returns>
        Task UnSharedCustomer(List<CustomerInfo> customer);

        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<bool> IsExist(Guid customerId, Guid userId);
    }
}
