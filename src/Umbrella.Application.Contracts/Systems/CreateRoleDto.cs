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
    public class CreateRoleDto : IValidatableObject
    {
        public Guid Id { get; set; }

        [JsonProperty("status")]
        public int IsPublic { get; set; }

        public string Code { get; set; }

        [JsonProperty("remark")]
        public string Description { get; set; }

        public bool? EnablePasswordLifetime { get; set; }
        public bool? GrantedPermissions { get; set; }

        public string Name { get; set; }

        public string? NormalizedName { get; set; }

        public string? SelectPermissions { get; set; }

        public int SortIndex { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var localization = validationContext.GetRequiredService<IStringLocalizer<UmbrellaResource>>();
            if (Name.IsNullOrWhiteSpace())
            {
                yield return new ValidationResult(
                    localization["ErrorCode100003", nameof(Name)],
                    new[] { nameof(Name) }
                );
            }
        }
    }
}
