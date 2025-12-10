using System;

namespace Umbrella.Models.Social
{
    public class SearchSocialUserDto: SearchRequestBase
    {
        public int Type { get; set; }
        public DateTime[]? CreateTime { get; set; }
    }
}
