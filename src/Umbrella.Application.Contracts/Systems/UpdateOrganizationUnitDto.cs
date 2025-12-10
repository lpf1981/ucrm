using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Umbrella.Localization;

namespace Umbrella.Systems
{
    public class UpdateOrganizationUnitDto : IValidatableObject
    {
        public string DisplayName { get; set; }

        public Guid Id { get; set; }

        public Guid? ParentId { get; set; }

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