using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    /// <summary>
    /// 店铺审核记录
    /// </summary>
    [Serializable]
    [Table("U_StoreAuthorizationLogs")]
    public class StoreAuthorizationLogs : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public StoreAuthorizationLogs()
        {
        }
        [JsonConstructor]
        public StoreAuthorizationLogs(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 标题
        /// </summary>
        [StringLength(254, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string Title { get; set; }

        /// <summary>
        /// 所在店铺
        /// </summary>
        public Guid? StoreId { get; set; }

        /// <summary>
        /// 实体名
        /// </summary>
        [StringLength(254, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string EntityName { get; set; }

        /// <summary>
        /// 信息
        /// </summary>
        [StringLength(2000, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string AuthodInfo { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
