using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;

namespace Umbrella.Users
{
    /// <summary>
    /// 名片查看记录
    /// </summary>
    [Serializable]
    [Table("U_BusinessCardRecords")]
    public class BusinessCardRecords : FullAuditedAggregateRoot<Guid>
    {
        public BusinessCardRecords()
        {
        }
        [JsonConstructor]
        public BusinessCardRecords(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 名片ID
        /// </summary>
        public Guid BusinessCardId { get; set; }

        /// <summary>
        /// 通过分享记录进来查看
        /// </summary>
        public Guid? SharedId { get; set; }

        /// <summary>
        /// 日期(yyyy-mmm-dd)，按天统计查询数量
        /// </summary>
        [StringLength(20)]
        public string DateName { get; set; }
        
        /// <summary>
        /// 查看次数
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 记录详情
        /// </summary>
        [StringLength(500, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string RecordDetails { get; set; }
    }
}
