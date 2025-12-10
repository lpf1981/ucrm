using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;

namespace Umbrella.Users
{
    /// <summary>
    /// 租户套餐
    /// </summary>
    [Serializable]
    [Table("U_TenantPackage")]
    public class TenantPackage : FullAuditedAggregateRoot<Guid>
    {
        public TenantPackage()
        {
        }
        [JsonConstructor]
        public TenantPackage(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 套餐名，唯一
        /// </summary>
        [Required(ErrorMessage = "请输入{0}")]
        [StringLength(30, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string Name { get; set; }

        /// <summary>
        /// 租户套餐状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(254, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string? Remark{ get; set; }

        /// <summary>
        /// 关联的菜单编号
        /// </summary>
        public string? MenuIds{ get; set; }

    }
}
