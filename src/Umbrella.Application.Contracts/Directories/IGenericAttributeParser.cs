using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Volo.Abp.Application.Services;

namespace Umbrella.Directories
{
    public interface IGenericAttributeParser : IApplicationService
    {
        /// <summary>
        /// 获取选定的签出属性
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>选定的签出属性</returns>
        Task<IList<GenericAttributeDto>> ParseGenericAttribute(string attributesXml);

        /// <summary>
        /// 获取签出属性值
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>签出属性值</returns>
        Task<IEnumerable<(GenericAttributeDto attribute, IEnumerable<GenericAttributeValueDto> values)>> ParseGenericAttributeValues(string attributesXml);

        /// <summary>
        /// 获取选定的签出属性值
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <param name="checkoutAttributeId">签出属性标识符</param>
        /// <returns>签出属性值</returns>
        List<string> ParseValues(string attributesXml, Guid checkoutAttributeId);

        /// <summary>
        /// 添加属性
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <param name="ca">签出属性</param>
        /// <param name="value">价值</param>
        /// <returns>属性</returns>
        string AddGenericAttribute(string attributesXml, GenericAttributeDto ca, string value);

        /// <summary>
        /// 检查是否满足某个属性的条件（如果指定）。如果未指定条件，则返回“null”
        /// </summary>
        /// <param name="attribute">签出属性</param>
        /// <param name="selectedAttributesXml">所选属性（XML格式）</param>
        /// <returns>结果</returns>
        Task<bool?> IsConditionMet(GenericAttributeDto attribute, string selectedAttributesXml);

        /// <summary>
        /// 移除属性
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <param name="attribute">签出属性</param>
        /// <returns>更新结果（XML格式）</returns>
        string RemoveGenericAttribute(string attributesXml, GenericAttributeDto attribute);
    }
}
