using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Directories
{
    /// <summary>
    /// 地址管理的业务类
    /// </summary>
    public interface IAddressAppService : IApplicationService
    {
        #region 

        /// <summary>
        /// 删除地址信息
        /// </summary>
        /// <param name="input">地区ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid input);

        /// <summary>
        /// 删除地址信息
        /// </summary>
        /// <param name="input">地区ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid? userId, Guid input);

        /// <summary>
        /// 插入地址信息
        /// </summary>
        /// <param name="input">地址信息</param>
        /// <returns>返回地址信息</returns>
        Task<Guid> CreateAsync(CreateAddressInfoDto input);

        /// <summary>
        /// 更新地址
        /// </summary>
        /// <param name="input">地址</param>
        /// <returns>返回地址信息</returns>
        Task<bool> UpdateAsync(AddressInfoDto input);

        /// <summary>
        /// 更新地址
        /// </summary>
        /// <param name="input">地址</param>
        /// <returns>返回地址信息</returns>
        Task<bool> UpdateAsync(Guid? userId,AddressInfoDto input);

        /// <summary>
        /// 按省/市标识符获取地址总数
        /// </summary>
        /// <param name="stateProvinceId">省/市 标签</param>
        /// <returns>地址数量</returns>
        Task<int> GetAddressTotalByStateProvinceIdAsync(Guid addressId);

        /// <summary>
        /// 按地址标识符获取地址
        /// </summary>
        /// <param name="addressId">地址ID</param>
        /// <returns>地址数据</returns>
        Task<AddressInfoDto> GetAsync(Guid addressId);

        /// <summary>
        /// 获取用户默认地址
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<AddressInfoDto> GetDefaultAddress(Guid? userId);

        /// <summary>
        /// 获取一个值，该值指示地址是否有效（可以保存）
        /// </summary>
        /// <param name="address">验证地址</param>
        /// <returns>结果</returns>
        Task<bool> IsAddressValidAsync(AddressInfoDto address);

        /// <summary>
        /// 查找一个地址信息
        /// </summary>
        /// <param name="source">数据源</param>
        /// <param name="name">名字</param>
        /// <param name="lastName">姓氏</param>
        /// <param name="phoneNumber">电话号码</param>
        /// <param name="email">邮箱</param>
        /// <param name="faxNumber">传真</param>
        /// <param name="address1">地址1</param>
        /// <param name="address2">地址22</param>
        /// <param name="city">城市</param>
        /// <param name="stateProvinceId">省份</param>
        /// <param name="zipPostalCode">邮编</param>
        /// <param name="customAttributes">自定义地址属性</param>
        /// <returns>Address</returns>
        AddressInfoDto FindAddress(
            List<AddressInfoDto> source,
            string name,
            string phoneNumber,
            string email,
            string faxNumber,
            string address1,
            string address2,
            string city,
            Guid? stateProvinceId,
            string zipPostalCode,
            string customAttributes);

        /// <summary>
        /// 复制地址信息
        /// </summary>
        /// <param name="address">地址信息</param>
        /// <returns>地址的副本</returns>
        AddressInfoDto CloneAddress(AddressInfoDto address);
        #endregion

        #region Customer address mapping

        /// <summary>
        /// 移除用户地址关联
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="addressId">地址ID</param>
        /// <returns>无返回值</returns>
        Task RemoveCustomerAddressAsync(Guid customerId, Guid addressId);

        /// <summary>
        /// 插入用户地址关联
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="addressId">地址ID</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task InsertCustomerAddressAsync(Guid customerId, Guid addressId);

        /// <summary>
        /// 获取用户的地址信息
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <returns>
        /// 返回用户的地址信息
        /// </returns>
        Task<List<AddressInfoDto>> GetAddressesByCustomerIdAsync(Guid customerId);

        /// <summary>
        /// 获取用户关联地址
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="addressId">地址ID</param>
        /// <returns>
        /// 返回一个地址信息
        /// </returns>
        Task<AddressInfoDto> GetCustomerAddressAsync(Guid customerId, Guid addressId);

        /// <summary>
        /// 获取账单地址
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="addressId">地址ID</param>
        /// <returns>
        /// 返回一个地址信息
        /// </returns>
        Task<AddressInfoDto> GetCustomerBillingAddressAsync(Guid customerId, Guid addressId);

        /// <summary>
        /// 获取快递地址
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="addressId">地址ID</param>
        /// <returns>
        /// 返回一个地址信息
        /// </returns>
        Task<AddressInfoDto> GetCustomerShippingAddressAsync(Guid customerId, Guid addressId);

        #endregion

    }
}
