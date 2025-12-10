/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：广告位的实体类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221230
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Directories
* │　类    名：AdvertPosition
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
    /// 广告位的实体类
    /// </summary>
    [Serializable]
    [Table("U_AdvertPosition")]
    public class AdvertPosition : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public AdvertPosition()
        {
        }
        [JsonConstructor]
        public AdvertPosition(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 名称
        /// </summary>
        [Display(Name = "名称")]
        [Required(ErrorMessage = "请输入{0}")]
        [StringLength(120, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string AdvertPositionName { get; set; }

        /// <summary>
        /// 位置编码
        /// </summary>
        [Display(Name = "位置编码")]
        [Required(ErrorMessage = "请输入{0}")]
        [StringLength(32, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string Code { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Display(Name = "是否启用")]
        [Required(ErrorMessage = "请输入{0}")]
        public bool IsEnable { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        [Required(ErrorMessage = "请输入{0}")]
        public int Sort { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
