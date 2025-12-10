using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    public class CreateTenantDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 账号额度
        /// </summary>
        public int AccountCount { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string ContactMobile { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 租户标准化名字
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 租户包ID
        /// </summary>
        public Guid PackageId { get; set; }

        /// <summary>
        /// 用户密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 账户状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        [EmailAddress]
        public string? AdminEmailAddress { get; set; }

        /// <summary>
        /// 网站地址
        /// </summary>
        public string Domain { get; set; }

    }
}
