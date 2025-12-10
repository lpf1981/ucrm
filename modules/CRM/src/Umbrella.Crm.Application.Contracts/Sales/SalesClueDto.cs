using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    public class SalesClueDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 成功几率
        /// </summary>
        public int? Probability { get; set; }

        /// <summary>
        /// 预计金额
        /// </summary>
        public int? ExpectedAmount { get; set; }

        /// <summary>
        /// 关联的公司ID
        /// </summary>
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// 销售编号
        /// </summary>
        [StringLength(64)]
        public string? SaleNumber { get; set; }

        /// <summary>
        /// 等级
        /// </summary>
        public int Grade { get; set; }

        /// <summary>
        /// 阶段
        /// </summary>
        [StringLength(20)]
        public string Stage { get; set; }

        /// <summary>
        /// 机会来源
        /// </summary>
        [StringLength(50)]
        public string? SaleSource { get; set; }

        /// <summary>
        /// 机会类型
        /// </summary>
        [StringLength(20)]
        public string? SaleType { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [StringLength(500)]
        public string? Remarks { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 客户ID
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// 客户名
        /// </summary>
        [StringLength(50)]
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// 联系电话
        /// </summary>
        [StringLength(20)]
        public string Telephone { get; set; } = string.Empty;

        /// <summary>
        /// 联系人
        /// </summary>
        [StringLength(50)]
        public string Contacts { get; set; } = string.Empty;

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; } = string.Empty;

        /// <summary>
        /// QQ
        /// </summary>
        public string QQ { get; set; } = string.Empty;

        /// <summary>
        /// 微信
        /// </summary>
        public string Wechat { get; set; } = string.Empty;

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// 所在地
        /// </summary>
        public Guid AreaId { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string DetailAddress { get; set; } = string.Empty;

        /// <summary>
        /// 所属行业
        /// </summary>
        public Guid IndustryId { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public Guid OwnerUserId { get; set; }

        /// <summary>
        /// 转化状态,true 表示已转换
        /// </summary>
        public bool TransformStatus { get; set; }

        /// <summary>
        /// 跟进状态
        /// </summary>
        public bool FollowUpStatus { get; set; }

        /// <summary>
        /// 最后跟进时间
        /// </summary>
        public DateTime? ContactLastTime { get; set; }

        /// <summary>
        /// 最后跟进内容
        /// </summary>
        public string? ContactLastContent { get; set; } = string.Empty;

        /// <summary>
        /// 下次联系时间
        /// </summary>
        public DateTime? ContactNextTime { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
