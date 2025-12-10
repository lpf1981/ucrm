using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class ServiceConversationDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 会话所属用户
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 最后聊天时间
        /// </summary>
        public DateTime? LastMessageTime { get; set; }

        /// <summary>
        /// 最后聊天内容
        /// </summary>
        public string LastMessageContent { get; set; }

        /// <summary>
        /// 最后发送的消息类型
        /// </summary>
        public int LastMessageContentType { get; set; }

        /// <summary>
        /// 管理端置顶
        /// </summary>
        public bool AdminPinned { get; set; }

        /// <summary>
        /// 用户是否可见
        /// false - 可见，默认值 true - 不可见，用户删除时设置为 true
        /// </summary>
        public bool userDeleted { get; set; }

        /// <summary>
        /// 管理员是否可见
        /// false - 可见，默认值 true - 不可见，管理员删除时设置为 true
        /// </summary>
        public bool AdminDeleted { get; set; }

        /// <summary>
        /// 管理员未读消息数
        /// 用户发送消息时增加，管理员查看后扣减
        /// </summary>
        public int AdminUnreadMessageCount { get; set; }

        public string UserAvatar { get; set; }
        public string UserNickname { get; set; }
        
    }
}
