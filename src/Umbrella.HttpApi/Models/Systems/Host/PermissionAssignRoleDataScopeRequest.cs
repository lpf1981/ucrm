using System;
using System.Collections.Generic;

namespace Umbrella.Models.Systems.Host
{
    public class PermissionAssignRoleDataScopeRequest
    {
        /// <summary>
        /// 角色编号
        /// </summary>
        public Guid RoleId { get; set; }

        /// <summary>
        /// 数据范围
        /// </summary>
        public int DataScope { get; set; }

        /// <summary>
        /// 部门编号列表
        /// </summary>
        public List<Guid> DataScopeDeptIds { get; set; }
    }
}
