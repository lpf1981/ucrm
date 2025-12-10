using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace Umbrella.Users
{
    /// <summary>
    /// 会员经验记录
    /// </summary>
    [Serializable]
    [Table("U_UserExperienceRecord")]
    public class UserExperienceRecord : FullAuditedAggregateRoot<Guid>
    {
        public UserExperienceRecord()
        {
        }
        [JsonConstructor]
        public UserExperienceRecord(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 用户编号
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public int BusinessType { get; set; }

        /// <summary>
        /// 业务编号
        /// </summary>
        public string BusinessId { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 经验
        /// </summary>
        public int Experience { get; set; }

        /// <summary>
        /// 变更后的经验
        /// </summary>
        public int TotalExperience { get; set; }
    }
}
