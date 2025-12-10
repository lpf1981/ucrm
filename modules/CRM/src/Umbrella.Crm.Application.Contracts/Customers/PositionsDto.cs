/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：职位的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20220922
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：TaskReminderDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 职位的实体映射
    /// </summary>
    public class PositionsDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 是否登录
        /// </summary>
        public bool NeedLogin { get; set; }

        /// <summary>
        /// 缩略图
        /// </summary>
        [MaxLength(200)]
        public string Thumbnail { get; set; } = string.Empty;

        /// <summary>
        /// 职位名
        /// </summary>
        [MaxLength(50)]
        public string PositionName { get; set; } = string.Empty;

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [MaxLength(500)]
        public string Remarks { get; set; } = string.Empty;
    }
}
