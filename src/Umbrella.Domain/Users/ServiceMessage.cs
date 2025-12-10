using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;

namespace Umbrella.Users
{
    /// <summary>
    /// 客服消息
    /// </summary>
    [Serializable]
    [Table("U_ServiceMessage")]
    public class ServiceMessage : FullAuditedAggregateRoot<Guid>
    {
        public ServiceMessage()
        {
        }
        [JsonConstructor]
        public ServiceMessage(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 会话编号
        /// </summary>
        public Guid ConversationId { get; set; }

        /// <summary>
        /// 发送人编号
        /// 存储的是用户编号
        /// </summary>
        public Guid SenderId { get; set; }

        /// <summary>
        /// 发送人类型
        /// </summary>
        public int SenderType { get; set; }

        /// <summary>
        /// 接收人编号
        /// 存储的是用户编号
        /// </summary>
        public Guid ReceiverId { get; set; }

        /// <summary>
        /// 接收人类型
        /// </summary>
        public int ReceiverType { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public int ContentType { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        ///  是/否已读
        /// </summary>
        public bool ReadStatus { get; set; }
    }
}
