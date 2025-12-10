using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Directories
{
    public interface IAddressRepository : IRepository<AddressInfo, Guid>
    {

        #region 按省/省标识符获取地址总数

        /// <summary>
        /// 按省/市标识符获取地址总数
        /// </summary>
        /// <param name="stateProvinceId">省/市 标签</param>
        /// <returns>地址数量</returns>
        Task<int> GetAddressTotalByStateProvinceId(Guid stateProvinceId);
        #endregion

        #region 查找一个地址信息

        /// <summary>
        /// 查找一个地址信息
        /// </summary>
        /// <param name="source">数据源</param>
        /// <param name="name">名字</param>
        /// <param name="phoneNumber">电话号码</param>
        /// <param name="email">邮箱</param>
        /// <param name="faxNumber">传真</param>
        /// <param name="address1">地址1</param>
        /// <param name="address2">地址22</param>
        /// <param name="city">城市</param>
        /// <param name="county">国家</param>
        /// <param name="stateProvinceId">省份</param>
        /// <param name="zipPostalCode">邮编</param>
        /// <param name="countryId">国家ID</param>
        /// <param name="customAttributes">自定义地址属性</param>
        /// <returns>Address</returns>
        Task<AddressInfo> FindAddress(
            List<AddressInfo> source,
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
        #endregion

        #region 复制地址信息

        /// <summary>
        /// 复制地址信息
        /// </summary>
        /// <param name="address">地址信息</param>
        /// <returns>地址的副本</returns>
        AddressInfo CloneAddress(AddressInfo address);
        #endregion
    }
}
