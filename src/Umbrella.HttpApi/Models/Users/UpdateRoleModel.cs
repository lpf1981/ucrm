using Newtonsoft.Json;
using System;

namespace Umbrella.Models.Users
{
    public class UpdateRoleModel
    {
        public Guid Id { get; set; }

        [JsonProperty("status")]
        public int IsPublic { get; set; }

        public string Code { get; set; }

        [JsonProperty("remark")]
        public string Description { get; set; }

        public  bool? EnablePasswordLifetime { get; set; }
        public bool? GrantedPermissions { get; set; }

        public string Name { get; set; }

        public string? NormalizedName { get; set; }


        public string? SelectPermissions { get; set; }

        [JsonProperty("sort")]
        public int SortIndex { get; set; }
    }
}
