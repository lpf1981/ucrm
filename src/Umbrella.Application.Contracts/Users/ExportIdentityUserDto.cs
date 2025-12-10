using System;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace Umbrella.Users
{
    public class ExportIdentityUserDto
    {
        [DisplayName ("用户名")]
        public string UserName { get; set; }

        [DisplayName("真实名称")]
        public string Name { get; set; }

        [DisplayName("邮箱")]
        public string Email { get; set; }

        [DisplayName("手机号码")]
        public string PhoneNumber { get; set; }

        public bool IsActive { get; set; }


        [DisplayName("状态")]
        public string Status => IsActive ? "启用" : "禁用";

        public DateTime CreationTime { get; set; }

        [DisplayName("创建时间")]
        public string CreationTimeFormat => CreationTime.ToString("yyyy-MM-dd hh:mm:ss");
    }
}
