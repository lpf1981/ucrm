/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建项目任务映射
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20220922
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects
* │　类    名：CreateProjectTaskDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 创建项目任务映射
    /// </summary>
    public class CreateProjectTaskDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 任务名
        /// </summary>
        [MaxLength(254)]
        public string ProjectTaskName { get; set; } = string.Empty;

        /// <summary>
        /// 任务接收人
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 任务接收时间
        /// </summary>
        public DateTime? AcceptanceTime { get; set; }
    }
}
