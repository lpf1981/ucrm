using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class ServiceMessageDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 会话编号
        /// </summary>
        public Guid ConversationId { get; set; }

        /// <summary>
        /// 发送人编号
        /// 存储的是用户编号
        /// </summary>
        public Guid SenderId { get; set; }

        public string SenderAvatar { get;set; }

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
