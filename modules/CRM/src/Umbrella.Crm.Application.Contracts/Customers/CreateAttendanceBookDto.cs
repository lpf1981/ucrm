/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：创建考勤的映射类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200526
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：CreateAttendanceBookDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 创建考勤的映射类
    /// </summary>
    public class CreateAttendanceBookDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 异常数
        /// </summary>
        public string AbnormalNumber { get; set; } = string.Empty;

        /// <summary>
        /// 校验树
        /// </summary>
        public string CheckNumber { get; set; } = string.Empty;

        /// <summary>
        /// 打卡地址1
        /// </summary>
        public string ClockAddress1 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡地址2
        /// </summary>
        public string ClockAddress2 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡地址3
        /// </summary>
        public string ClockAddress3 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡地址4
        /// </summary>
        public string ClockAddress4 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡时间1
        /// </summary>
        public DateTime? ClockTime1 { get; set; }

        /// <summary>
        /// 打卡时间2
        /// </summary>
        public DateTime? ClockTime2 { get; set; }

        /// <summary>
        /// 打卡时间3
        /// </summary>
        public DateTime? ClockTime3 { get; set; }

        /// <summary>
        /// 打卡时间4
        /// </summary>
        public DateTime? ClockTime4 { get; set; }

        /// <summary>
        /// 打卡开始时间1
        public string ClockStart1 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡开始时间2
        /// </summary>
        public string ClockStart2 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡开始时间3
        /// </summary>
        public string ClockStart3 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡开始时间4
        /// </summary>
        public string ClockStart4 { get; set; } = string.Empty;

        /// <summary>
        /// 坐标1
        /// </summary>
        public string Coordinate1 { get; set; } = string.Empty;

        /// <summary>
        /// 坐标2
        /// </summary>
        public string Coordinate2 { get; set; } = string.Empty;

        /// <summary>
        /// 坐标3
        /// </summary>
        public string Coordinate3 { get; set; } = string.Empty;

        /// <summary>
        /// 坐标4
        /// </summary>
        public string Coordinate4 { get; set; } = string.Empty;

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid CustomerId { get; set; }

    }
}
