using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Umbrella.Crm.Customers;
using Umbrella.Systems;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.System
{
    public class CustomerConfigDto : FullAuditedEntityDto<Guid>
    {
        public int DataType { get; set; }

        /// <summary>
        /// 规则适用人群
        /// </summary>
        public List<Guid>? UserIds { get; set; }

        [NotMapped]
        public List<CustomerInfoDto> Users { get; set; }

        /// <summary>
        /// 规则适用部门
        /// </summary>
        public List<Guid>? DeptIds { get; set; }

        [NotMapped]
        public List<OrganizationUnitDto>  Depts { get; set; }

        /// <summary>
        /// 数量上限
        /// </summary>
        public int MaxCount { get; set; }

        /// <summary>
        /// 成交客户是否占有拥有客户数
        /// </summary>
        public bool DealCountEnabled { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
