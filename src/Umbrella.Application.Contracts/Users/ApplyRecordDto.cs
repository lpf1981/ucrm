using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class ApplyRecordDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 申请人
        /// </summary>
        [StringLength(50)]
        public string ApplyName { get; set; }

        /// <summary>
        /// 用户名（审核通过后的租户名）
        /// </summary>
        [Required]
        [StringLength(128)]
        public string UserName { get; set; }

        /// <summary>
        /// 申请理由
        /// </summary>
        [StringLength(254)]
        public string Reasons { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        [StringLength(100)]
        public string Email { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [StringLength(32)]
        public string ApplyerPhone { get; set; }

        /// <summary>
        /// 域名
        /// </summary>
        public string Domain { get; set; }

        /// <summary>
        /// 公司名
        /// </summary>
        [StringLength(100)]
        public string CompanyName { get; set; }

        /// <summary>
        /// 公司地址
        /// </summary>
        [StringLength(254)]
        public string CompanyAddress { get; set; }

        /// <summary>
        /// 公司电话
        /// </summary>
        [StringLength(32)]
        public string CompanyPhone { get; set; }

        /// <summary>
        /// 公司法人
        /// </summary>
        [StringLength(50)]
        public string LegalPerson { get; set; }

        /// <summary>
        /// 公司税号
        /// </summary>
        [StringLength(50)]
        public string TaxNo { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 审核备注
        /// </summary>
        public string? AuditNote { get; set; }

        /// <summary>
        /// 租户包ID
        /// </summary>
        public Guid PackageId { get; set; }

        /// <summary>
        /// 套餐名
        /// </summary>
        public string PackageName { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
