using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 用户和机会关联信息
    /// </summary>
    public class CreateOpportunitiesRelationshipDto : CreationAuditedEntityDto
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
    }
}
