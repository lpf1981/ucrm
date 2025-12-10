using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    /// BusinessStatusType:商机状态组实体类.
    /// </summary>
    [Serializable]
    [Table("C_M_BusinessStatusType")]
    public class BusinessStatusType : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public BusinessStatusType()
        {
        }
        [JsonConstructor]
        public BusinessStatusType(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 状态类型名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int SortIndex { get; set; }

        //使用的部门编号
        public string? DeptIds { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

    }
}
