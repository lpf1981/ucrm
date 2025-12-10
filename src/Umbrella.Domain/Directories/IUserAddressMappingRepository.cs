using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Directories
{
    public interface IUserAddressMappingRepository : IRepository<UserAddressMapping, Guid>
    {
        #region 删除数据

        /// <summary>
        /// 删除客户地址映射记录
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="address">地址信息</param>
        /// <returns>异步，无返回值</returns>
        Task RemoveCustomerAddressAsync(Guid userId, Guid addressId);
        #endregion

        #region 插入客户地址映射记录
        /// <summary>
        /// 插入客户地址映射记录
        /// </summary>
        /// <param name="customer">用户信息</param>
        /// <param name="address">地址信息</param>
        /// <returns>无返回值</returns>
        Task InsertCustomerAddressAsync(Guid userId, Guid addressId);
        #endregion

        #region 获取映射到客户的地址列表
        /// <summary>
        /// 获取映射到客户的地址列表
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <returns>
        /// 异步，返回地址列表</returns>
        Task<List<AddressInfo>> GetAddressesByCustomerIdAsync(Guid customerId);
        #endregion

        #region 获取映射到客户的地址
        /// <summary>
        /// 获取映射到客户的地址
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="addressId">地址ID</param>
        /// <returns> 异步，返回地址信息</returns>
        Task<AddressInfo> GetCustomerAddressAsync(Guid customerId, Guid addressId);
        #endregion


        #region 获取客户帐单地址
        /// <summary>
        /// 获取客户帐单地址
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="billingAddressId">账单ID</param>
        /// <returns> 异步，返回地址信息</returns>
        Task<AddressInfo> GetCustomerBillingAddressAsync(Guid userId, Guid billingAddressId);
        #endregion

        #region 获取客户快递地址
        /// <summary>
        /// 获取客户快递地址
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="shippingAddressId">快递地址</param>
        /// <returns> 异步，返回地址信息</returns>
        Task<AddressInfo> GetCustomerShippingAddressAsync(Guid userId, Guid shippingAddressId);

        #endregion
    }
}
