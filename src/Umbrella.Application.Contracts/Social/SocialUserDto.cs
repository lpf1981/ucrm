using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Social
{
    public class SocialUserDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 社交平台的类型
        /// 枚举 {@link SocialTypes}
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 社交 openid
        /// </summary>
        public string Openid { get; set; }

        /// <summary>
        /// 社交 token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 原始 Token 数据，一般是 JSON 格式
        /// </summary>
        public string RawTokenInfo { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string Nickname { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 原始用户数据，一般是 JSON 格式
        /// </summary>
        public string RawUserInfo { get; set; }

        /// <summary>
        /// 最后一次的认证 code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 最后一次的认证 state
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
