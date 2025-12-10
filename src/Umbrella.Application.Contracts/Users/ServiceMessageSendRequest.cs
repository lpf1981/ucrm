using System;

namespace Umbrella.Users
{
    public class ServiceMessageSendRequest
    {
        /// <summary>
        /// 会话编号
        /// </summary>
        public Guid ConversationId { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public int ContentType { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 发送人编号
        /// </summary>
        public Guid SenderId { get; set; }

        /// <summary>
        /// 发送人类型
        /// </summary>
        public int SenderType { get; set; }
    }
}
