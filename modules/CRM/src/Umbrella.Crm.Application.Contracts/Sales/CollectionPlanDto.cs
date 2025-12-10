/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：个人执行计划实体类的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20220922
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Sales
* │　类    名：CollectionPlanDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 个人执行计划实体类的实体映射
    /// </summary>
    public class CollectionPlanDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 批准人
        /// </summary>
        [StringLength(50)]
        public string Approval { get; set; } = string.Empty;

        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(500)]
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// 日期
        /// </summary>
        public DateTime? DueDates { get; set; }

        /// <summary>
        /// 批准的描述
        /// </summary>
        [MaxLength(50)]
        public string Entry { get; set; } = string.Empty;

        /// <summary>
        /// 发票
        /// </summary>
        [MaxLength(500)]
        public string Invoice { get; set; } = string.Empty;

        /// <summary>
        /// 联系人
        /// </summary>
        [MaxLength(1000)]
        public string Contents { get; set; } = string.Empty;

        /// <summary>
        /// 父ID
        /// </summary>
        public Guid ParentID { get; set; }

        /// <summary>
        /// 付款
        /// </summary>
        [StringLength(20)]
        public string Payment { get; set; } = string.Empty;

        /// <summary>
        /// 百分比
        /// </summary>
        public int Percentage { get; set; }

        /// <summary>
        /// 到账金额
        /// </summary>
        public int? ReceivedAmount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
