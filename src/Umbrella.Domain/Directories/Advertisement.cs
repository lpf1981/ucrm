using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Directories
{
    /// <summary>
    /// 广告的实体类
    /// </summary>
    [Serializable]
    [Table("U_Advertisement")]
    public class Advertisement : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Advertisement()
        {
        }
        [JsonConstructor]
        public Advertisement(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 位置序列
        /// </summary>
        [Display(Name = "位置序列")]
        [Required(ErrorMessage = "请输入{0}")]
        public Guid PositionId { get; set; }

        /// <summary>
        /// 广告名称
        /// </summary>
        [Display(Name = "广告名称")]
        [Required(ErrorMessage = "请输入{0}")]
        [StringLength(50, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string AdvertName { get; set; }

        /// <summary>
        /// 广告图片id
        /// </summary>
        [Display(Name = "广告图片id")]
        [Required(ErrorMessage = "请输入{0}")]
        [StringLength(255, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public long PictureId { get; set; }

        /// <summary>
        /// 属性值
        /// </summary>
        [Display(Name = "属性值")]
        [Required(ErrorMessage = "请输入{0}")]
        [StringLength(255, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string AdvertValue { get; set; }

        /// <summary>
        /// 属性值说明
        /// </summary>
        [Display(Name = "属性值说明")]
        [StringLength(255, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string Describe { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [Display(Name = "排序")]
        [Required(ErrorMessage = "请输入{0}")]
        public int Sort { get; set; }

        /// <summary>
        /// 广告位置编码
        /// </summary>
        [Display(Name = "广告位置编码")]
        [StringLength(32, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string Code { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        [Display(Name = "类型")]
        [Required(ErrorMessage = "请输入{0}")]
        public int AdvertType { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
