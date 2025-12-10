using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 用户和机会关联信息
    /// </summary>
    public class OpportunitiesRelationshipDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 关联的用户
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Crm 类型
        /// </summary>
        public int DataType { get; set; }

        /// <summary>
        /// 数据编号
        /// </summary>
        public Guid DataId { get; set; }

        /// <summary>
        /// 权限级别
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        public string DeptName { get; set; }

        /// <summary>
        /// 岗位名称数组
        /// </summary>
        public List<string> PostNames { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
