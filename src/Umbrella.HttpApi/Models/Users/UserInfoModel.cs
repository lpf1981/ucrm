using System;
using System.Collections.Generic;

namespace Umbrella.Models.Users
{
    public class UserInfoModel
    {
        public List<string> Permissions { get; set; }

        public string[] Roles { get; set; }
        public UserModel User { get; set; }
        public bool IsSetUser { get; set; }
        public List<RouteRaw> Menus { get; set; }
    }

    public class RouteRaw {
        public string Icon { get; set; }
        public string Name { get; set; }
        public string Component { get; set; }
        public string ComponentName { get; set; }
        public string Path { get; set; }
        public bool KeepAlive { get; set; }
        public bool Visible { get; set; }
        public Guid ParentId { get; set; }
        public bool AlwaysShow { get; set; }
        public List<RouteRaw> Children { get; set; }

    }

    public class UserModel
    {
        public Guid Id { get; set; }
        public string Avatar { get; set; }
        public string Nickname { get; set; }
        public Guid DeptId { get; set; }
    }
}
