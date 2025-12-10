using System;

namespace Umbrella.Users
{

    public class AppServiceMessageSendRequest
    {
        /// <summary>
        /// 消息
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public int ContentType { get; set; }

        public int SenderType { get; set; }
        public Guid SenderId { get; set; }
    }
}
