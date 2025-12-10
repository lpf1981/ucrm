namespace Umbrella.Models.Social
{
    public class SocialUserUnbindRequest
    {
        /// <summary>
        /// 社交平台的类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 社交用户的 openid
        /// </summary>
        public string Openid { get; set; }
    }
}
