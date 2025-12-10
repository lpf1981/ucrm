using System;

namespace Umbrella.Models.Users.Admin
{
    public class SearchSocialUserModel : SearchRequestBase
    {
        public int? Type { get; set; }
        public string? Openid { get; set; }
        public string? Nickname { get; set; }
        public DateTime[]? CreateTime { get; set; }
    }
}
