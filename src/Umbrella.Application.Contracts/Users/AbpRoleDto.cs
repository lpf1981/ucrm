using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Umbrella.Users
{
    public class AbpRoleDto
    {
        public Guid Id { get; set;}

        [Required]
        public string Name { get; set; }

        public string NormalizedName { get; set; }

        [JsonProperty("remark")]
        public string? Description { get; set; }

        public List<string> SelectPermissions { get; set; }

        public List<string> GrantedPermissions { get; set; }

        [JsonProperty("status")]
        public int IsPublic { get; set; }

        /// <summary>
        /// 获取或设置客户编号
        /// </summary>
        public string Code { get; set; }

        [JsonProperty("sort")]
        public int SortIndex { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示客户是否必须在指定时间后更改密码
        /// </summary>
        public bool EnablePasswordLifetime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? CreationTime { get; set; }

    }
}
