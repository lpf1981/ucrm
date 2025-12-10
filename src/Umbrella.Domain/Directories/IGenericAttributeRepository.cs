using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Xml;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Directories
{
    public interface IGenericAttributeRepository : IRepository<GenericAttribute, Guid>
    {
        /// <summary>
        /// 根据实体ID和KEY获取数据
        /// </summary>
        /// <param name="entityId">实体ID</param>
        /// <param name="keyGroup">组的Key</param>
        /// <returns>返回符合条件列表</returns>
        Task<List<GenericAttribute>> GetAttributesForEntityAsync(Guid entityId, string keyGroup);

        /// <summary>
        /// 保存属性值
        /// </summary>
        /// <typeparam name="TPropType">属性类型</typeparam>
        /// <param name="entity">实体</param>
        /// <param name="key">KEY</param>
        /// <param name="value">值</param>
        /// <param name="storeId">存储标识符；如果此属性对所有存储都可用，则传递0</param>
        /// <returns>无返回值</returns>
        Task SaveAttributeAsync<TPropType>(Entity<Guid> entity, string key, TPropType value, Guid storeId);

        /// <summary>
        /// 保存属性值
        /// </summary>
        /// <typeparam name="TPropType">属性类型</typeparam>
        /// <param name="entity">实体</param>
        /// <param name="key">KEY</param>
        /// <param name="value">值</param>
        /// <param name="storeId">存储标识符；如果此属性对所有存储都可用，则传递0</param>
        /// <returns>无返回值</returns>
        Task SaveAttributeAsync(Entity<Guid> entity, string key, string value, Guid storeId);

        /// <summary>
        /// 获取实体的属性
        /// </summary>
        /// <typeparam name="TPropType">属性类型</typeparam>
        /// <param name="entity">属性</param>
        /// <param name="key">名字</param>
        /// <param name="storeId">关联信息</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>返回属性</returns>
        Task<TPropType> GetAttributeAsync<TPropType>(Entity<Guid> entity, string key, Guid storeId, TPropType defaultValue = default);

        /// <summary>
        /// 获取实体的属性
        /// </summary>
        /// <typeparam name="TEntity">实体类型.</typeparam>
        /// <typeparam name="TPropType">属性类型.</typeparam>
        /// <param name="entityId">实体ID</param>
        /// <param name="key">名字</param>
        /// <param name="storeId">关联信息</param>
        /// <param name="defaultValue">默认值</param>
        /// <returns>返回属性</returns>
         Task<TPropType> GetAttributeAsync<TEntity, TPropType>(Guid entityId, string key, Guid storeId, TPropType defaultValue = default)
            where TEntity : Entity<Guid>;

        /// <summary>
        /// 保存
        /// </summary>
        /// <typeparam name="TPropType">属性类型</typeparam>
        /// <param name="entity">实体类型</param>
        /// <param name="key">key</param>
        /// <param name="value">值</param>
        /// <param name="storeId">店铺ID</param>
        /// <returns>返回值</returns>
        Task SaveAttributeAsync<TPropType>(IEntity entity, string key, TPropType value, Guid storeId);

        /// <summary>
        /// 获取选定的签出属性
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>选定的签出属性</returns>
        Task<List<GenericAttribute>> ParseAttributes(string attributesXml);

        /// <summary>
        /// 获取选定的签出属性标识符
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>选定的签出属性标识符</returns>
        Task<List<Guid>> ParseAttributeToGetIds(string attributesXml);
    }
}
