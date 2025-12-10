using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    public class CreateTenantPackageDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 套餐名，唯一
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 租户套餐状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? Remark { get; set; }

        /// <summary>
        /// 关联的菜单编号
        /// </summary>
        public List<Guid> MenuIds { get; set; }

    }
}
