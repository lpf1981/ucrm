using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    public interface IRolePermissionAppService : IApplicationService
    {
        /// <summary>
        /// 获取所有权限
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PermissionDto> GetPermissionAsync(GetPermissionDto input);

        /// <summary>
        /// 更新权限
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task UpdatePermissionAsync(UpdateRolePermissionsDto input);

        /// <summary>
        /// 获取用户所在组的ID列表
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<List<Guid>> GetUserRoleIdListByUserId(Guid userId);

        /// <summary>
        /// 分配用户组
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleIds"></param>
        /// <returns></returns>
        Task<bool> AssignUserRole(Guid userId, List<Guid> roleIds);

        /// <summary>
        /// 获取用户权限列表
        /// </summary>
        /// <returns></returns>
        Task<List<string>> GetGrantedPermissionsAsync();

        /// <summary>
        /// 给角色分配权限
        /// </summary>
        /// <param name="roleId">角色Id</param>
        /// <param name="permissionNames">权限名称列表</param>
        Task AssignPermissionsToRoleAsync(Guid roleId, List<string> permissionNames, bool? shouldOverride = false);

        /// <summary>
        /// 获取角色拥有的权限列表
        /// </summary>
        Task<List<string>> GetRolePermissionsAsync(Guid roleId);

    }
}
