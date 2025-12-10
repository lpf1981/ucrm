/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：度量维度
* │　作    者：David.Liu
* │
* │　版    本：0.01
* │　创建时间：chingcy - 20200624
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Shop.Products
* │　类    名：MeasureDimension
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Directories
{
    /// <summary>
    /// 度量维度
    /// </summary>
    [Serializable]
    [Table("U_MeasureDimension")]
    public class MeasureDimension : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public MeasureDimension()
        {
        }
        [JsonConstructor]
        public MeasureDimension(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 获取或设置名称
        /// </summary>
        [StringLength(256)]
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置系统关键字
        /// </summary>
        [StringLength(256)]
        public string SystemKeyword { get; set; }

        /// <summary>
        /// 获取或设置比率
        /// </summary>
        public int Ratio { get; set; }

        /// <summary>
        /// 获取或设置显示顺序
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
