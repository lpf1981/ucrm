using System;

namespace Umbrella.Models.Users.Admin
{
    public class SearchServiceMessageRequest: SearchRequestBase
    {
        public Guid? ConversationId { get; set; }
        public DateTime[]? CreateTime { get; set; }
    }
}
