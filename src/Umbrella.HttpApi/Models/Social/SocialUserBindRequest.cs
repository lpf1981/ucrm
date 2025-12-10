namespace Umbrella.Models.Social
{
    public class SocialUserBindRequest
    {
        /// <summary>
        /// 社交平台的类型
        /// </summary>
        /// <param name=""></param>
        public int SocialType { get; set; }

        /// <summary>
        /// 授权码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string State { get; set; }

        public string OpenId { get; set; }
    }
}
