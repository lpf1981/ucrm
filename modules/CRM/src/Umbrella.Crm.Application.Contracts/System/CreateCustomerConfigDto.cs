using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.System
{
    public class CreateCustomerConfigDto : CreationAuditedEntityDto
    {
        public int DataType { get; set; }

        /// <summary>
        /// 规则适用人群
        /// </summary>
        public List<Guid>? UserIds { get; set; }

        /// <summary>
        /// 规则适用部门
        /// </summary>
        public List<Guid>? DeptIds { get; set; }

        /// <summary>
        /// 数量上限
        /// </summary>
        public int MaxCount { get; set; }

        /// <summary>
        /// 成交客户是否占有拥有客户数
        /// </summary>
        public bool DealCountEnabled { get; set; }

    }
}
