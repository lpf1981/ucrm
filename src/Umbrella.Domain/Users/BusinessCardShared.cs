using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    /// <summary>
    /// 名片分享记录
    /// </summary>
    [Serializable]
    [Table("U_BusinessCardSharedLogs")]
    public class BusinessCardShared : FullAuditedAggregateRoot<Guid>
    {
        public BusinessCardShared()
        {
        }
        [JsonConstructor]
        public BusinessCardShared(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 分享的名片ID
        /// </summary>
        public Guid BusinessCardId { get; set; }

        /// <summary>
        /// 分享人ID
        /// </summary>
        public Guid Shareder { get; set; }

        /// <summary>
        /// 转分享的ID
        /// </summary>
        public Guid? TransferID { get; set; }

        /// <summary>
        /// 时间（按天统计）
        /// </summary>
        [StringLength(30, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string DateName { get; set; }

        /// <summary>
        /// 分享的次数
        /// </summary>
        public int SharedNum { get; set; }

        /// <summary>
        /// 记录详情
        /// </summary>
        [StringLength(500, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string RecordDetails { get; set; }
    }
}
