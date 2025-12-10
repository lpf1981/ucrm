/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建考勤设置的映射类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200526
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：CreateAttendanceSettingDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 创建考勤设置的映射类
    /// </summary>
    public class CreateAttendanceSettingDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 创建人的名字
        /// </summary>
        public string Creator { get; set; } = string.Empty;

        /// <summary>
        /// 差异时间
        /// </summary>
        public int? DiffTime { get; set; }

        /// <summary>
        /// 时间1
        /// </summary>
        public string ClockTime1 { get; set; } = string.Empty;

        /// <summary>
        /// 时间2
        /// </summary>
        public string ClockTime2 { get; set; } = string.Empty;

        /// <summary>
        /// 时间3
        /// </summary>
        public string ClockTime3 { get; set; } = string.Empty;

        /// <summary>
        /// 时间4
        /// </summary>
        public string ClockTime4 { get; set; } = string.Empty;

        /// <summary>
        /// 关联的设置ID
        /// </summary>
        public Guid? SettingId { get; set; }

    }
}
