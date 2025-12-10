using System;

namespace Umbrella.Models.Users.Admin
{
    public class PagedTenantPackageVO: SearchRequestBase
    {
        public string? Name { get; set; }
        public int? Status { get; set; }
        public DateTime[]? CreateTime { get; set; }
    }
}
