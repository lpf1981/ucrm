using System;

namespace Umbrella.Users
{
    public class ConversationUpdatePinnedRequest
    {
        /// <summary>
        /// 编号
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 管理端置顶
        /// </summary>
        public bool AdminPinned { get; set; }
    }
}
