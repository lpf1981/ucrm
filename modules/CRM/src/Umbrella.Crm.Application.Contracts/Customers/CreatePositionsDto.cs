/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建职位的映射类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200413
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：CreatePositionsDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 创建职位的映射类
    /// </summary>
    public class CreatePositionsDto : CreationAuditedEntityDto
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
        /// 备注
        /// </summary>
        [MaxLength(500)]
        public string Remarks { get; set; } = string.Empty;
    }
}
