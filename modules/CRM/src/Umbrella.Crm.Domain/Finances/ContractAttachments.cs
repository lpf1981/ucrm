/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：合同附件的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200340
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Finances
* │　类    名：ContractAttachments
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// ContractAttachments:合同附件实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_ContractAttachments")]
    public class ContractAttachments : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public ContractAttachments()
        {
        }
        [JsonConstructor]
        public ContractAttachments(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 合同ID
        /// </summary>
        public Guid ContractId { get; set; }

        /// <summary>
        /// 附件名
        /// </summary>
        [StringLength(254)]
        public string AttachmentName { get; set; }

        /// <summary>
        /// 附件类型
        /// </summary>
        [StringLength(50)]
        public string AttachmentType { get; set; }

        /// <summary>
        /// 附件大小
        /// </summary>
        public int AttachmentSize { get; set; }

        /// <summary>
        /// 文件路径
        /// </summary>
        [StringLength(254)]
        public string FilePath { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [StringLength(500)]
        public string Remarks { get; set; }
    }
}
