namespace Umbrella.Tools
{
    public static class ShareHelper
    {
        /// <summary>
        /// 分享URL压缩（type-invite-id-teamId  type=场景类型  invite=邀请码  id=场景ID值  teamId=拼团ID）
        /// </summary>
        /// <param name="type">场景类型</param>
        /// <param name="invite">邀请码</param>
        /// <param name="id">场景ID值</param>
        /// <param name="teamId">拼团ID</param>
        /// <returns>返回加密URL</returns>
        public static string ShareParameterEncode(string type, string invite, string id, string teamId)
        {
            var newUrl = type + "-" + invite + "-" + id + "-" + teamId;
            return newUrl;
        }

        /// <summary>
        /// 分享URL解压缩
        /// </summary>
        /// <param name="url">已经压缩的url，多个-组成的url</param>
        /// <returns>返回URL地址</returns>
        public static string ShareParameterDecode(string url)
        {
            var urlArr = url.Split("-");
            var newUrl = "type=" + urlArr[0] + "&invite=" + urlArr[1] + "&id=" + urlArr[2] + "&teamId=" + urlArr[3];
            return newUrl;
        }

        /// <summary>
        /// 用户ID简单加密
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回加密后的字段</returns>
        public static string GetShareCode(Guid userId)
        {
            //string code = ((userId + 16888) * 3).ToString();

            return string.Empty;
        }

        /// <summary>
        /// 用户ID简单解密
        /// </summary>
        /// <param name="shareCode">加密的字段</param>
        /// <returns>返回用户ID</returns>
        public static long GetUserId(string shareCode)
        {
            if (long.TryParse(shareCode, out long userId))
            {
                return (userId / 3) - 16888;
            }

            return 0;
        }
    }
}
