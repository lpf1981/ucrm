using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Directories
{
    public interface IAddressAttributeAppService : IApplicationService
    {
        #region 删除

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid input);
        #endregion

        #region  获取所有地址属性

        /// <summary>
        /// 获取所有地址属性
        /// </summary>
        /// <returns>地址属性</returns>
        Task<List<AddressAttributeDto>> GetAllAddressAttributesAsync();
        #endregion

        #region 插入地址属性

        /// <summary>
        /// 插入地址属性
        /// </summary>
        /// <param name="input">要添加的地址属性</param>
        /// <returns>返回新增数据</returns>
        Task<Guid> CreateAsync(CreateAddressAttributeDto input);
        #endregion

        #region 更新地址属性

        /// <summary>
        /// 更新地址属性
        /// </summary>
        /// <param name="input">要更新的地址属性</param>
        /// <returns>返回更新后的数据</returns>
        Task<bool> UpdateAsync(AddressAttributeDto input);
        #endregion

        #region 按地址属性标识符获取地址属性值

        /// <summary>
        /// 按地址属性标识符获取地址属性值
        /// </summary>
        /// <param name="addressAttributeId">地址属性标识符</param>
        /// <returns>地址属性值</returns>
        Task<List<AddressAttributeValueDto>> GetAddressAttributeValuesAsync(Guid addressAttributeId);
        #endregion

        #region 获取地址属性值

        /// <summary>
        /// 获取地址属性值
        /// </summary>
        /// <param name="addressAttributeValueId">地址属性值标识符</param>
        /// <returns>地址属性值</returns>
        Task<AddressAttributeValueDto> GetAddressAttributeValueByIdAsync(Guid addressAttributeValueId);
        #endregion

        #region 插入地址属性值

        /// <summary>
        /// 插入地址属性值
        /// </summary>
        /// <param name="addressAttributeValue">新增的地址属性值</param>
        /// <returns>返回新增的数据ID</returns>
        Task<Guid> InsertAddressAttributeValueAsync(CreateAddressAttributeValueDto addressAttributeValue);
        #endregion

        #region 更新地址属性值

        /// <summary>
        /// 更新地址属性值
        /// </summary>
        /// <param name="addressAttributeValue">地址属性值</param>
        /// <returns>无返回值</returns>
        Task<bool> UpdateAddressAttributeValueAsync(AddressAttributeValueDto addressAttributeValue);
        #endregion

        #region 获取选定的地址属性

        /// <summary>
        /// 获取选定的地址属性
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>所选地址属性</returns>
        Task<IList<AddressAttributeDto>> ParseAddressAttributesAsync(string attributesXml);
        #endregion

        #region 获取地址属性值

        /// <summary>
        /// 获取地址属性值
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>地址属性值</returns>
        Task<List<AddressAttributeValueDto>> ParseAddressAttributeValuesAsync(string attributesXml);
        #endregion

        #region 获取所选地址属性值

        /// <summary>
        /// 获取所选地址属性值
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <param name="addressAttributeId">地址属性标识符</param>
        /// <returns>地址属性值</returns>
        Task<List<string>> ParseValuesAsync(string attributesXml, Guid addressAttributeId);
        #endregion

        #region 获取用户地址属性

        /// <summary>
        /// 获取用户地址属性
        /// </summary>
        /// <param name="attributeValues">控件类型ID</param>
        /// <returns>
        /// 返回json类型数据
        /// </returns>
        Task<string> ParseCustomAddressAttributesAsync(string attributeValues);
        #endregion

        string AddAddressAttribute(string attributesXml, AddressAttributeDto attribute, string value);

        Task<List<string>> GetAttributeWarningsAsync(string attributesXml);

    }
}
