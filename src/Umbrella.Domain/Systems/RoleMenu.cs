using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Systems
{
    /// <summary>
    /// 菜单
    /// </summary>
    [Serializable]
    [Table("U_RoleMenu")]
    public class RoleMenu : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public RoleMenu(){}
        [JsonConstructor]
        public RoleMenu(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 角色ID
        /// </summary>
        public Guid RoleId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 菜单ID
        /// </summary>
        public Guid MenuId { get; set; }
    }
}
