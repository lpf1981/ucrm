/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：考情设置
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：AttendanceSetting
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
    /// AttendanceSetting:考勤设置实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_AttendanceSetting")]
    public class AttendanceSetting : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public AttendanceSetting()
        {
        }
        [JsonConstructor]
        public AttendanceSetting(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 创建人的名字
        /// </summary>
        [StringLength(50)]
        public string Creator { get; set; } = string.Empty;

        /// <summary>
        /// 差异时间
        /// </summary>
        public int? DiffTime { get; set; }

        /// <summary>
        /// 时间1
        /// </summary>
        [StringLength(200)]
        public string ClockTime1 { get; set; } = string.Empty;

        /// <summary>
        /// 时间2
        /// </summary>
        [StringLength(200)]
        public string ClockTime2 { get; set; } = string.Empty;

        /// <summary>
        /// 时间3
        /// </summary>
        [StringLength(200)]
        public string ClockTime3 { get; set; } = string.Empty;

        /// <summary>
        /// 时间4
        /// </summary>
        [StringLength(200)]
        public string ClockTime4 { get; set; } = string.Empty;

        /// <summary>
        /// 关联的设置ID
        /// </summary>
        public Guid? SettingId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
