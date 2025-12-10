using System;
using System.Collections.Generic;

namespace Umbrella.Models.Systems.Host
{
    public class PermissionAssignRoleMenuRequest
    {
        /// <summary>
        /// 角色编号
        /// </summary>
        public Guid RoleId { get; set; }

        /// <summary>
        /// 菜单编号列表
        /// </summary>
        public List<Guid> MenuIds { get; set; }
    }
}
