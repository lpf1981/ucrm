using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    public class CreateBusinessStatusDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 状态类型编号
        /// </summary>
        public Guid TypeId { get; set; }

        /// <summary>
        /// 状态名
        /// </summary>
        public string StatusName { get; set; }

        /// <summary>
        /// 赢单率，百分比
        /// </summary>
        public int Percent { get; set; }

        /// <summary>
        /// 使用的部门编号
        /// </summary>
        public List<Guid>? DeptIds { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int SortIndex { get; set; }
    }
}
