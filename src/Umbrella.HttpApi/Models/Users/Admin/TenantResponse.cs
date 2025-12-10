using System;

namespace Umbrella.Models.Users.Admin
{
    public class TenantResponse
    {
        public bool Success { get; set; }
        public Guid? TenantId { get; set; }
        public string? Name { get; set; }
        public string? NormalizedName { get; set; }
        public bool IsActive { get; set; }
    }
}
