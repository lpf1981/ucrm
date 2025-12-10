/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建电话记录的实体映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200415
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：CreateCommunicationRecordDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 创建电话记录的实体映射
    /// </summary>
    public class CreateCommunicationRecordDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 备注
        /// </summary>
        [MaxLength(1000)]
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// 地点
        /// </summary>
        [MaxLength(200)]
        public string Place { get; set; } = string.Empty;

        /// <summary>
        /// 概要
        /// </summary>
        [MaxLength(200)]
        public string Profile { get; set; } = string.Empty;

        /// <summary>
        /// 公司ID
        /// </summary>
        public Guid CompanyID { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        [MaxLength(64)]
        public string CustomerNumber { get; set; } = string.Empty;

        /// <summary>
        /// 通话时间
        /// </summary>
        public DateTime? CallTime { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        [MaxLength(4000)]
        public string Details { get; set; } = string.Empty;
    }
}
