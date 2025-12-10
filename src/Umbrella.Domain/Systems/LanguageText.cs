using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Umbrella.Tools;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Systems
{
    [Serializable]
    [Table("U_LanguageText")]
    public class LanguageText : FullAuditedEntity<Guid>, IMultiTenant
    {
        public LanguageText()
        {
        }
        [JsonConstructor]
        public LanguageText(Guid id)
        {
            Id = id;
        }
        public LanguageText(
            Guid id,
            string cultureName,
            string resourceName,
            string name,
            string value,
            Guid? tenantId = null
        ) : base(id)
        {
            SetResourceName(resourceName);
            SetCultureName(cultureName);
            SetName(name);
            SetValue(value);
            TenantId = tenantId;
        }

        public Guid? TenantId { get; private set; }

        /// <summary>
        /// 语言名称
        /// </summary>
        [StringLength(254)]
        public string CultureName { get; private set; }

        /// <summary>
        /// 资源名称
        /// </summary>
        [StringLength(254, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string ResourceName { get; private set; }

        /// <summary>
        /// 名称
        /// </summary>
        [StringLength(254, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string Name { get; private set; }

        /// <summary>
        /// 值
        /// </summary>
        [StringLength(254, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string Value { get; private set; }

        /// <summary>
        /// 设置资源名称
        /// </summary>        
        private void SetResourceName(string resourceName)
        {
            Guard.NotNullOrWhiteSpace(resourceName, nameof(resourceName), 128);
            ResourceName = resourceName;
        }

        /// <summary>
        /// 设置语言名称
        /// </summary>        
        private void SetCultureName(string cultureName)
        {
            Guard.NotNullOrWhiteSpace(cultureName, nameof(cultureName), 128);
            CultureName = cultureName;
        }

        /// <summary>
        /// 设置名称
        /// </summary>        
        private void SetName(string name)
        {
            Guard.NotNullOrWhiteSpace(name, nameof(name), 256);
            Name = name;
        }

        /// <summary>
        /// 设置值
        /// </summary>        
        private void SetValue(string value)
        {
            Guard.NotNullOrWhiteSpace(value, nameof(value), 256);
            Value = value;
        }

        /// <summary>
        /// 更新语言文本
        /// </summary> 
        public void Update(
            string cultureName,
            string resourceName,
            string name,
            string value
        )
        {
            SetResourceName(resourceName);
            SetCultureName(cultureName);
            SetName(name);
            SetValue(value);
        }
    }
}
