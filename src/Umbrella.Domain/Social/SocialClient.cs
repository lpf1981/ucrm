using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Social
{
    /// <summary>
    /// 社交客户端
    /// </summary>
    [Serializable]
    [Table("U_SocialClient")]
    public class SocialClient : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public SocialClient()
        {
        }
        [JsonConstructor]
        public SocialClient(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 应用名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 社交类型
        /// 枚举 SocialTypes
        /// </summary>
        public int SocialType { get; set; }

        /// <summary>
        /// 用户类型
        /// 目的：不同用户类型，对应不同的小程序，需要自己的配置
        /// 枚举 UserTypes
        /// </summary>
        public int UserType { get; set; }

        /// <summary>
        /// 状态
        /// 枚举 CommonStatusTypes
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 客户端 id
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// 客户端 Secret
        /// </summary>
        public string ClientSecret { get; set; }

        /// <summary>
        /// 代理编号
        /// 目前只有部分“社交类型”在使用：
        /// 1. 企业微信：对应授权方的网页应用 ID
        /// </summary>
        public string? AgentId { get; set; }

        /// <summary>
        /// 范围
        /// </summary>
        public string? Scope { get; set; }

        /// <summary>
        /// 跳转地址
        /// </summary>
        public string? RedirectUri { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        public string? AlipayPublicKey { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? UnionId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? StackOverflowKey { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
