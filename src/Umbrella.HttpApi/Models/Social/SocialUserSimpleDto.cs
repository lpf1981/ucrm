using System;

namespace Umbrella.Models.Social
{
    public class SocialUserSimpleDto
    {
        public Guid Id { get; set; }
        public int Type { get; set; }
        public string OpenId { get; set; }
        public string Nickname { get; set; }
        public string Avatar { get; set; } // 这里修正了原 Java 误写成 nickname
    }
}
