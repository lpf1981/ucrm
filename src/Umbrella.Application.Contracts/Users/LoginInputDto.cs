using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;
using Umbrella.Localization;
using Volo.Abp.Auditing;

namespace Umbrella.Users
{
    public class LoginInputDto : IValidatableObject
    {
        /// <summary>
        /// 用户名或者邮箱
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        [DisableAuditing]
        public string Password { get; set; }
      
        public string? TenantName { get; set; }

        public bool RememberMe { get; set; }

        public string? LoginType { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string? CaptchaVerification { get; set; }
        public string? SocialType { get; set; }
        public string? SocialCode { get; set; }
        public string? SocialState { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var localization = validationContext.GetRequiredService<IStringLocalizer<UmbrellaResource>>();
            if (Username.IsNullOrWhiteSpace())
            {
                yield return new ValidationResult(
                    localization["ErrorCode100003", nameof(Username)],
                    new[] { "Username" }
                );
            }

            if (Password.IsNullOrWhiteSpace())
            {
                yield return new ValidationResult(
                    localization["ErrorCode100003", nameof(Password)],
                    new[] { "Password" }
                );
            }
        }
    }
}
