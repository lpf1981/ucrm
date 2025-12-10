using System;
using System.Collections.Generic;

namespace Umbrella.Models.Systems.Host
{
    public class PermissionAssignUserRoleRequest
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 角色编号列表
        /// </summary>
        public List<Guid> RoleIds { get; set; }
    }
}
