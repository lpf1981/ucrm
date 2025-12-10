using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;

namespace Umbrella.Systems
{
    [Serializable]
    [Table("U_DictionaryType")]
    public class DictionaryType : FullAuditedEntity<Guid>
    {
        public DictionaryType()
        {
        }
        [JsonConstructor]
        public DictionaryType(Guid id)
        {
            Id = id;
        }
        [Required(ErrorMessage = "字典名称不能为空")]
        [StringLength(100, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string Name { get; set; }

        [Required(ErrorMessage = "字典类型不能为空")]
        [StringLength(100, ErrorMessage = "【{0}】类型长度不能超过 100 个字符")]
        public string DictType { get; set; }

        /// <summary>
        /// 状态，参见 CommonStatusEnum 枚举类
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(500)]
        public string? Remarks { get; set; }

        /// <summary>
        /// 关联的字典数据
        /// </summary>
        public List<DictionaryData> DictData { get; set; }
}
}
