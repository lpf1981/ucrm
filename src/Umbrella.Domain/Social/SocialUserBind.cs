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

namespace Umbrella.Social
{
    /// <summary>
    /// 社交用户的绑定
    /// </summary>
    [Serializable]
    [Table("U_SocialUserBind")]
    public class SocialUserBind : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public SocialUserBind()
        {
        }
        [JsonConstructor]
        public SocialUserBind(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 关联的用户编号
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public int UserType { get; set; }

        /// <summary>
        /// 社交平台的用户编号
        /// </summary>
        public Guid SocialUserId { get; set; }

        /// <summary>
        /// 社交平台的类型
        /// </summary>
        public int SocialType { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
