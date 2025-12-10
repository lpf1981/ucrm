using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 商机实体
    /// </summary>
    public class BusinessDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 商机名称
        /// </summary>
        [StringLength(200)]
        [JsonProperty("name")]
        public string BusinessName { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// 跟进状态
        /// </summary>
        public bool FollowUpStatus { get; set; }

        /// <summary>
        /// 最后跟进时间
        /// </summary>
        public DateTime ContactLastTime { get; set; }

        /// <summary>
        /// 下次联系时间
        /// </summary>
        public DateTime ContactNextTime { get; set; }

        /// <summary>
        /// 负责人的用户编号
        /// </summary>
        public Guid OwnerUserId { get; set; }

        /// <summary>
        /// 商机状态组编号
        /// </summary>
        public Guid? StatusTypeId { get; set; }

        /// <summary>
        /// 商机状态编号
        /// </summary>
        public Guid StatusId { get; set; }

        /// <summary>
        /// 结束状态
        /// </summary>
        public int EndStatus { get; set; }

        /// <summary>
        /// 结束时的备注
        /// </summary>
        [StringLength(500)]
        public string? EndRemark { get; set; }

        /// <summary>
        /// 预计成交日期
        /// </summary>
        public DateTime DealTime { get; set; }

        /// <summary>
        /// 产品总金额，单位：元
        /// </summary>
        public int TotalProductPrice { get; set; }

        /// <summary>
        /// 整单折扣，百分比
        /// </summary>
        public int DiscountPercent { get; set; }

        /// <summary>
        /// 商机总金额，单位：元
        /// </summary>
        public int TotalPrice { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(500)]
        public string? Remarks { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
