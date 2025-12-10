using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;

namespace Umbrella.Users
{
    /// <summary>
    /// 名片盒
    /// </summary>
    [Serializable]
    [Table("U_CardCase")]
    public class CardCase : FullAuditedAggregateRoot<Guid>
    {
        public CardCase()
        {
        }
        [JsonConstructor]
        public CardCase(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 名片ID
        /// </summary>
        public Guid BusinessCardId { get; set; }

        /// <summary>
        /// 名片关联到的用户
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 收藏人ID
        /// </summary>
        public Guid CollectorsId { get; set; }
    }
}
