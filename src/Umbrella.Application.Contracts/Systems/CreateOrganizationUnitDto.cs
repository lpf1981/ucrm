using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Umbrella.Localization;

namespace Umbrella.Systems
{
    public class CreateOrganizationUnitDto : IValidatableObject
    {
        /// <summary>
        /// 显示名
        /// </summary>
        [JsonProperty("name")]
        public string DisplayName { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        [JsonProperty("orgCode")]
        public string? Code { get; set; }

        /// <summary>
        /// 父ID
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public Guid? LeaderUserId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string? Email { get; set; }

        [JsonProperty("sort")]
        public int SortIndex { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var localization = validationContext.GetRequiredService<IStringLocalizer<UmbrellaResource>>();
            if (DisplayName.IsNullOrWhiteSpace())
            {
                yield return new ValidationResult(
                    localization["ErrorCode100003", nameof(DisplayName)],
                    new[] { nameof(DisplayName) }
                );
            }
        }
    }
}