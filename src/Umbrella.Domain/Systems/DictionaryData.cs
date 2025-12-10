using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;

namespace Umbrella.Systems
{
    /// <summary>
    /// 数据字典
    /// </summary>
    [Serializable]
    [Table("U_DictionaryData")]
    public class DictionaryData : FullAuditedEntity<Guid>
    {
        public DictionaryData()
        {
        }
        [JsonConstructor]
        public DictionaryData(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 字典编码
        /// </summary>
        [Required]
        [StringLength(64)]
        public string DictType { get; set; }

        /// <summary>
        /// 显示名
        /// </summary>
        [Required]
        [StringLength(64)]
        public string DisplayText { get; set; }

        /// <summary>
        /// 字典的值
        /// </summary>
        [StringLength(128)]
        public string DictionaryValue { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int SortIndex { get; set; }

        public int Status { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        [StringLength(1024)]
        public string? Description { get; set; }

        [StringLength(128)]
        public string? ColorType { get; set; }

        public Guid? DictionaryTypeId { get; set; }

        [StringLength(254)]
        public string? CssClass { get; set; }
    }
}
