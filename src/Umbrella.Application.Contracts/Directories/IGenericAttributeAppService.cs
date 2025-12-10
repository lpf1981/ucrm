using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Identity;

namespace Umbrella.Directories
{
    /// <summary>
    /// 泛型属性的业务类
    /// </summary>
    public interface IGenericAttributeAppService : IApplicationService
    {
        /// <summary>
        /// 删除属性
        /// </summary>
        /// <param name="input">属性ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid input);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="attributes">属性Ids</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAttributes(List<Guid> attributes);

        /// <summary>
        /// 获取一个属性
        /// </summary>
        /// <param name="input">属性ID</param>
        /// <returns>返回属性值</returns>
        Task<GenericAttributeDto> GetAsync(Guid input);

        /// <summary>
        /// 插入属性
        /// </summary>
        /// <param name="input">添加的数据</param>
        /// <returns>返回添加的数据</returns>
        Task<Guid> CreateAsync(CreateGenericAttributeDto input);

        /// <summary>
        /// 更新属性
        /// </summary>
        /// <param name="input">更新的数据</param>
        /// <returns>返回更新的数据</returns>
        Task<bool> UpdateAsync(GenericAttributeDto input);

        /// <summary>
        /// 根据实体ID和KEY获取数据
        /// </summary>
        /// <param name="entityId">实体ID</param>
        /// <param name="keyGroup">组的Key</param>
        /// <returns>返回符合条件列表</returns>
        Task<List<GenericAttributeDto>> GetAttributesForEntityAsync(Guid entityId, string keyGroup);

        /// <summary>
        /// 保存属性值
        /// </summary>
        /// <typeparam name="TPropType">属性类型</typeparam>
        /// <param name="entity">实体</param>
        /// <param name="key">KEY</param>
        /// <param name="value">值</param>
        /// <param name="storeId">存储标识符；如果此属性对所有存储都可用，则传递0</param>
        /// <returns>无返回值</returns>
        Task SaveAttributeAsync<TPropType>(EntityDto<Guid> entity, string key, string value, Guid storeId);

        Task SaveAttributeAsync<TPropType>(IdentityUserDto? entity, string key, string value, Guid storeId);

        /// <summary>
        /// 保存属性值
        /// </summary>
        /// <typeparam name="TPropType">属性类型</typeparam>
        /// <param name="entity">实体</param>
        /// <param name="key">KEY</param>
        /// <param name="value">值</param>
        /// <param name="storeId">存储标识符；如果此属性对所有存储都可用，则传递0</param>
        /// <returns>无返回值</returns>
        Task SaveAttributeAsync(EntityDto<Guid> entity, string key, string value, Guid storeId);

        /// <summary>
        /// 获取实体的属性
        /// </summary>
        /// <typeparam name="TPropType">属性类型</typeparam>
        /// <param name="entity">属性</param>
        /// <param name="key">名字</param>
        /// <param name="storeId">关联信息</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>返回属性</returns>
        Task<TPropType> GetAttributeAsync<TPropType>(Guid entityId, string entityName, string key, Guid? storeId=null, TPropType? defaultValue = default);

        /// <summary>
        /// 获取选定的签出属性
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>选定的签出属性</returns>
        Task<List<GenericAttributeDto>> ParseAttributes(string attributesXml);

        /// <summary>
        /// 获取一个属性值
        /// </summary>
        /// <param name="input">属性ID</param>
        /// <returns>返回属性值</returns>
        Task<GenericAttributeValueDto> GetValueAsync(Guid input);

        /// <summary>
        /// 格式属性
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <param name="customer">用户</param>
        /// <param name="separator">分离器</param>
        /// <param name="htmlEncode">指示是否对（HTML）值进行编码的值</param>
        /// <param name="renderPrices">指示是否显示价格的值</param>
        /// <param name="allowHyperlinks">一个值，指示是否可以呈现to-HTML超链接标记（如果需要）</param>
        /// <returns>属性</returns>
        Task<string> FormatAttributes(
            string attributesXml,
            IdentityUserDto customer,
            string separator = "<br />",
            bool htmlEncode = true,
            bool renderPrices = true,
            bool allowHyperlinks = true);

        /// <summary>
        /// 获取选定的签出属性值
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <param name="checkoutAttributeId">签出属性标识符</param>
        /// <returns>签出属性值</returns>
        List<string> ParseValues(string attributesXml, Guid attributeId);
    }
}
