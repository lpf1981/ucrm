/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：考勤薄
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200407
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：AttendanceBook
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// AttendanceBook:考勤实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_AttendanceBook")]
    public class AttendanceBook : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public AttendanceBook()
        {
        }
        [JsonConstructor]
        public AttendanceBook(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 异常数
        /// </summary>
        [StringLength(200)]
        public string AbnormalNumber { get; set; } = string.Empty;

        /// <summary>
        /// 校验数
        /// </summary>
        [StringLength(200)]
        public string CheckNumber { get; set; } = string.Empty;

        /// <summary>
        /// 打卡地址1
        /// </summary>
        [StringLength(200)]
        public string ClockAddress1 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡地址2
        /// </summary>
        [StringLength(200)]
        public string ClockAddress2 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡地址3
        /// </summary>
        [StringLength(200)]
        public string ClockAddress3 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡地址4
        /// </summary>
        [StringLength(200)]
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
        /// </summary>
        [StringLength(200)]
        public string ClockStart1 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡开始时间2
        /// </summary>
        [StringLength(200)]
        public string ClockStart2 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡开始时间3
        /// </summary>
        [StringLength(200)]
        public string ClockStart3 { get; set; } = string.Empty;

        /// <summary>
        /// 打卡开始时间4
        /// </summary>
        [StringLength(200)]
        public string ClockStart4 { get; set; } = string.Empty;

        /// <summary>
        /// 坐标1
        /// </summary>
        [StringLength(200)]
        public string Coordinate1 { get; set; } = string.Empty;

        /// <summary>
        /// 坐标2
        /// </summary>
        [StringLength(200)]
        public string Coordinate2 { get; set; } = string.Empty;

        /// <summary>
        /// 坐标3
        /// </summary>
        [StringLength(200)]
        public string Coordinate3 { get; set; } = string.Empty;

        /// <summary>
        /// 坐标4
        /// </summary>
        [StringLength(200)]
        public string Coordinate4 { get; set; } = string.Empty;

        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(500)]
        public string Remarks { get; set; } = string.Empty;

        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
