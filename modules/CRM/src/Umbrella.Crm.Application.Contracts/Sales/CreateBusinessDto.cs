using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    public class CreateBusinessDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 商机名称
        /// </summary>
        public string BusinessName { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        public Guid? CustomerId { get; set; }

        /// <summary>
        /// 联系人id
        /// </summary>
        public Guid? ContactId { get; set; }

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
        public Guid? OwnerUserId { get; set; }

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
        public string EndRemark { get; set; }

        /// <summary>
        /// 预计成交日期
        /// </summary>
        public DateTime DealTime { get; set; }

        /// <summary>
        /// 产品总金额，单位：元
        /// </summary>
        public decimal TotalProductPrice { get; set; }

        /// <summary>
        /// 整单折扣，百分比
        /// </summary>
        public decimal DiscountPercent { get; set; }

        /// <summary>
        /// 商机总金额，单位：元
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
