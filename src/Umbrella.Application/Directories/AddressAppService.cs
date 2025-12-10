/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：地址管理的业务类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200610
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Directorys
* │　类    名：UserAddressService
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Configurations;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Caching;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Directories
{
    /// <summary>
    /// 地址管理的业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class AddressAppService : ApplicationService, IAddressAppService
    {
        #region Fields
        private readonly AddressSettings _addressSettings;
        private readonly IAddressRepository _addressRepository;
        private readonly ICountryRegionAppService _countryService;
        private readonly IAddressAttributeAppService _addressAttributeService;
        private readonly IUserAddressMappingRepository _addressMappingRepository;

        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="userAddressMappingRepository">用户地址映射</param>
        /// <param name="countryService">国家信息管理</param> 
        /// <param name="addressAttributeService">地区属性</param>
        /// <param name="repository">地区</param>
        public AddressAppService(
             IAddressRepository addressRepository,
             IUserAddressMappingRepository addressMappingRepository,
             ICountryRegionAppService countryService)
        {
            _addressRepository = addressRepository;
            _countryService = countryService;
        }
        #endregion

        #region Methods

        #region  address info

        #region 删除地址信息

        /// <summary>
        /// 删除地址信息
        /// </summary>
        /// <param name="input">地区ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteAsync(Guid input)
        {
            if (input == Guid.Empty)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }

            await _addressRepository.DeleteAsync(input);

            return true;
        }
        #endregion

        #region 删除地址信息

        /// <summary>
        /// 删除地址信息
        /// </summary>
        /// <param name="input">地区ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteAsync(Guid? userId, Guid input)
        {
            if (input == Guid.Empty|| !userId.HasValue)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }
            var data =await _addressRepository.AnyAsync(c => c.UserId == userId && c.Id == input);
            if (!data)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }
            await _addressRepository.DeleteAsync(input);

            return true;
        }
        #endregion

        #region 插入地址信息

        /// <summary>
        /// 插入地址信息
        /// </summary>
        /// <param name="input">地址信息</param>
        /// <returns>返回地址信息</returns>
        public async Task<Guid> CreateAsync(CreateAddressInfoDto input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }

            var entity = ObjectMapper.Map<CreateAddressInfoDto, AddressInfo>(input);

            var result = await _addressRepository.InsertAsync(entity);

            return result.Id;
        }

        #endregion

        #region 更新地址

        /// <summary>
        /// 更新地址
        /// </summary>
        /// <param name="input">地址</param>
        /// <returns>返回地址信息</returns>
        public async Task<bool> UpdateAsync(AddressInfoDto input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }
            var entity = ObjectMapper.Map<AddressInfoDto, AddressInfo>(input);

            var result = await _addressRepository.UpdateAsync(entity);

            return result != null;
        }

        #endregion

        #region 更新地址

        /// <summary>
        /// 更新地址
        /// </summary>
        /// <param name="input">地址</param>
        /// <returns>返回地址信息</returns>
        public async Task<bool> UpdateAsync(Guid? userId, AddressInfoDto input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }
            var data = await _addressRepository.GetAsync(input.Id);
            if (data == null)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }
            if (data.UserId != userId)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }
            var entity = ObjectMapper.Map<AddressInfoDto, AddressInfo>(input, data);

            var result = await _addressRepository.UpdateAsync(entity);

            return result != null;
        }
        #endregion

        #region 按省/省标识符获取地址总数

        /// <summary>
        /// 按省/市标识符获取地址总数
        /// </summary>
        /// <param name="stateProvinceId">省/市 标签</param>
        /// <returns>地址数量</returns>
        public async Task<int> GetAddressTotalByStateProvinceIdAsync(Guid addressId)
        {
            if (addressId == Guid.Empty)
            {
                return 0;
            }

            return await _addressRepository.GetAddressTotalByStateProvinceId(addressId);
        }
        #endregion

        #region 按地址标识符获取地址

        /// <summary>
        /// 按地址标识符获取地址
        /// </summary>
        /// <param name="addressId">地址ID</param>
        /// <returns>地址数据</returns>
        public async Task<AddressInfoDto> GetAsync(Guid addressId)
        {
            if (addressId == Guid.Empty)
            {
                return null;
            }

            var result = await _addressRepository.GetAsync(addressId);

            return ObjectMapper.Map<AddressInfo, AddressInfoDto>(result);
        }
        #endregion

        #region 获取用户默认地址

        /// <summary>
        /// 获取用户默认地址
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<AddressInfoDto> GetDefaultAddress(Guid? userId)
        {
            if (userId == Guid.Empty || !userId.HasValue)
            {
                return null;
            }

            var result = await _addressRepository.GetAsync(c=>c.UserId == userId && c.DefaultStatus);

            return ObjectMapper.Map<AddressInfo, AddressInfoDto>(result);
        }
        #endregion

        #region 获取一个值，该值指示地址是否有效（可以保存）

        /// <summary>
        /// 获取一个值，该值指示地址是否有效（可以保存）
        /// </summary>
        /// <param name="address">验证地址</param>
        /// <returns>结果</returns>
        public async Task<bool> IsAddressValidAsync(AddressInfoDto address)
        {
            if (address == null)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }

            if (string.IsNullOrWhiteSpace(address.Name))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(address.Email))
            {
                return false;
            }

            if (_addressSettings.StreetAddressEnabled && _addressSettings.StreetAddressRequired && string.IsNullOrWhiteSpace(address.Address1))
            {
                return false;
            }

            if (_addressSettings.StreetAddress2Enabled && _addressSettings.StreetAddress2Required && string.IsNullOrWhiteSpace(address.Address2))
            {
                return false;
            }

            if (_addressSettings.ZipPostalCodeEnabled && _addressSettings.ZipPostalCodeRequired && string.IsNullOrWhiteSpace(address.ZipPostalCode))
            {
                return false;
            }

            if (_addressSettings.StateProvinceEnabled)
            {
                if (address.ProvinceId == null || address.ProvinceId.Value == Guid.Empty)
                {
                    return false;
                }
                var states = await _countryService.GetAsync(address.ProvinceId.Value);
                if (states == null)
                {
                    return false;
                }
            }

            if (_addressSettings.CityEnabled && _addressSettings.CityRequired && string.IsNullOrWhiteSpace(address.CityName))
            {
                return false;
            }

            if (_addressSettings.PhoneEnabled && _addressSettings.PhoneRequired && string.IsNullOrWhiteSpace(address.PhoneNumber))
            {
                return false;
            }

            if (_addressSettings.FaxEnabled && _addressSettings.FaxRequired && string.IsNullOrWhiteSpace(address.FaxNumber))
            {
                return false;
            }

            var requiredAttributes = (await _addressAttributeService.GetAllAddressAttributesAsync()).Where(x => x.IsRequired);

            foreach (var requiredAttribute in requiredAttributes)
            {
                var value = await _addressAttributeService.ParseValuesAsync(address.CustomAttributes, requiredAttribute.Id);

                if (!value.Any() || string.IsNullOrEmpty(value[0]))
                {
                    return false;
                }
            }

            return true;
        }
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
        /// <param name="stateProvinceId">省份</param>
        /// <param name="zipPostalCode">邮编</param>
        /// <param name="countryId">国家ID</param>
        /// <param name="customAttributes">自定义地址属性</param>
        /// <returns>Address</returns>
        public virtual AddressInfoDto FindAddress(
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
            string customAttributes)
        {
            return source.Find(a => ((string.IsNullOrEmpty(a.Name) && string.IsNullOrEmpty(name)) || a.Name == name) &&
            ((string.IsNullOrEmpty(a.PhoneNumber) && string.IsNullOrEmpty(phoneNumber)) || a.PhoneNumber == phoneNumber) &&
            ((string.IsNullOrEmpty(a.Email) && string.IsNullOrEmpty(email)) || a.Email == email) &&
            ((string.IsNullOrEmpty(a.FaxNumber) && string.IsNullOrEmpty(faxNumber)) || a.FaxNumber == faxNumber) &&
            ((string.IsNullOrEmpty(a.Address1) && string.IsNullOrEmpty(address1)) || a.Address1 == address1) &&
            ((string.IsNullOrEmpty(a.Address2) && string.IsNullOrEmpty(address2)) || a.Address2 == address2) &&
            ((string.IsNullOrEmpty(a.CityName) && string.IsNullOrEmpty(city)) || a.CityName == city) &&
            ((a.ProvinceId == null && (stateProvinceId == null || stateProvinceId == Guid.Empty)) || (a.ProvinceId != null && a.ProvinceId == stateProvinceId)) &&
            ((string.IsNullOrEmpty(a.ZipPostalCode) && string.IsNullOrEmpty(zipPostalCode)) || a.ZipPostalCode == zipPostalCode) &&
            ((string.IsNullOrEmpty(a.CustomAttributes) && string.IsNullOrEmpty(customAttributes)) || a.CustomAttributes == customAttributes));
        }
        #endregion

        #region 复制地址信息

        /// <summary>
        /// 复制地址信息
        /// </summary>
        /// <param name="address">地址信息</param>
        /// <returns>地址的副本</returns>
        public virtual AddressInfoDto CloneAddress(AddressInfoDto address)
        {
            var addr = new AddressInfoDto
            {
                Email = address.Email,
                ProvinceId = address.ProvinceId,
                CityId = address.CityId,
                CityName = address.CityName,
                Address1 = address.Address1,
                Address2 = address.Address2,
                ZipPostalCode = address.ZipPostalCode,
                PhoneNumber = address.PhoneNumber,
                FaxNumber = address.FaxNumber,
                CustomAttributes = address.CustomAttributes,
            };

            return addr;
        }
        #endregion

        #endregion

        #region Customer address mapping

        #region 移除用户地址关联
        /// <summary>
        /// 移除用户地址关联
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="addressId">地址ID</param>
        /// <returns>无返回值</returns>
        public virtual async Task RemoveCustomerAddressAsync(Guid customerId, Guid addressId)
        {
            await _addressMappingRepository.RemoveCustomerAddressAsync(customerId, addressId);
        }
        #endregion

        #region 插入用户地址关联
        /// <summary>
        /// 插入用户地址关联
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="addressId">地址ID</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InsertCustomerAddressAsync(Guid customerId, Guid addressId)
        {
            await _addressMappingRepository.InsertCustomerAddressAsync(customerId, addressId);
        }
        #endregion

        #region 获取用户的地址信息

        /// <summary>
        /// 获取用户的地址信息
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <returns>
        /// 返回用户的地址信息
        /// </returns>
        public virtual async Task<List<AddressInfoDto>> GetAddressesByCustomerIdAsync(Guid customerId)
        {
            //准备数据
            return ObjectMapper.Map<List<AddressInfo>, List<AddressInfoDto>>(await _addressMappingRepository.GetAddressesByCustomerIdAsync(customerId));
        }
        #endregion

        #region 获取用户关联地址
        /// <summary>
        /// 获取用户关联地址
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="addressId">地址ID</param>
        /// <returns>
        /// 返回一个地址信息
        /// </returns>
        public virtual async Task<AddressInfoDto> GetCustomerAddressAsync(Guid customerId, Guid addressId)
        {
            if (customerId == Guid.Empty || addressId == Guid.Empty)
                return null;

            var result = ObjectMapper.Map<AddressInfo, AddressInfoDto>(await _addressMappingRepository.GetCustomerAddressAsync(customerId, addressId));
            return result;

        }
        #endregion

        #region 获取账单地址
        /// <summary>
        /// 获取账单地址
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="addressId">地址ID</param>
        /// <returns>
        /// 返回一个地址信息
        /// </returns>
        public virtual async Task<AddressInfoDto> GetCustomerBillingAddressAsync(Guid customerId, Guid addressId)
        {
            if (customerId == Guid.Empty || addressId == Guid.Empty)
                return null;

            var result =  ObjectMapper.Map<AddressInfo, AddressInfoDto>(await _addressMappingRepository.GetCustomerBillingAddressAsync(customerId, addressId));
            return result;
        }
        #endregion

        #region 获取快递地址
        /// <summary>
        /// 获取快递地址
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="addressId">地址ID</param>
        /// <returns>
        /// 返回一个地址信息
        /// </returns>
        public virtual async Task<AddressInfoDto> GetCustomerShippingAddressAsync(Guid customerId, Guid addressId)
        {
            if (customerId == Guid.Empty || addressId == Guid.Empty)
                return null;

            var result = ObjectMapper.Map<AddressInfo, AddressInfoDto>(await _addressMappingRepository.GetCustomerShippingAddressAsync(customerId, addressId));
            return result;
        }
        #endregion

        #endregion
        #endregion
    }
}
