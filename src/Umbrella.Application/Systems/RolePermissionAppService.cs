using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Permissions;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Data;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.PermissionManagement;

namespace Umbrella.Systems
{
    [RemoteService(IsEnabled = false)]
    public class RolePermissionAppService : ApplicationService, IRolePermissionAppService
    {
        #region Fields
        private readonly IPermissionAppService _rolePermissionAppService;
        private readonly PermissionOptions _permissionOptions;
        private readonly IIdentityUserRepository _userRepository;
        private readonly IdentityUserManager _userManager;
        private readonly IdentityRoleManager _roleManager;
        private readonly IPermissionDefinitionManager _permissionDefinitionManager;
        private readonly IPermissionChecker _permissionChecker;
        private readonly IDataFilter _dataFilter;
        #endregion

        #region Constructor
        public RolePermissionAppService(
                          IPermissionAppService rolePermissionAppService,
                          IOptions<PermissionOptions> permissionOptions,
                          IIdentityUserRepository userRepository,
                          IdentityUserManager userManager,
                          IdentityRoleManager roleManager,
                          IPermissionDefinitionManager permissionDefinitionManager,
                          IPermissionChecker permissionChecker,
                          IDataFilter dataFilter)
        {
            _rolePermissionAppService = rolePermissionAppService;
            _permissionOptions = permissionOptions.Value;
            _userRepository = userRepository;
            _userManager = userManager;
            _roleManager = roleManager;
            _permissionDefinitionManager = permissionDefinitionManager;
            _permissionChecker = permissionChecker;
            _dataFilter = dataFilter;
        }
        #endregion

        #region Methods

        #region 获取所有权限
        /// <summary>
        /// 获取所有权限
        /// </summary>
        public virtual async Task<PermissionDto> GetPermissionAsync(GetPermissionDto input)
        {
            var permissions = await _rolePermissionAppService.GetAsync(input.ProviderName, input.ProviderKey);
            return BuildTreeData(permissions.Groups);
        }
        #endregion

        #region 更新权限

        /// <summary>
        /// 更新权限
        /// </summary>
        [Authorize(IdentityPermissions.Roles.ManagePermissions)]
        public virtual async Task UpdatePermissionAsync(UpdateRolePermissionsDto input)
        {
            await _rolePermissionAppService.UpdateAsync(input.ProviderName, input.ProviderKey, input.UpdatePermissionsDto);
        }
        #endregion

        #region 获取用户所在组的ID列表

        /// <summary>
        /// 获取用户所在组的ID列表
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<List<Guid>> GetUserRoleIdListByUserId(Guid userId)
        {
            var roles = await _userRepository.GetRolesAsync(userId);
            return roles.Select(r => r.Id).ToList();
        }
        #endregion

        #region 分配用户组

        /// <summary>
        /// 分配用户组
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleIds"></param>
        /// <returns></returns>
        public async Task<bool> AssignUserRole(Guid userId, List<Guid> roleIds)
        {
            // 获取用户
            var user = await _userManager.GetByIdAsync(userId);

            // 获取当前用户的角色（用于清除旧角色）
            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Any())
            {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
            }

            // 根据 roleId 查询角色名称
            var roleNames = await _roleManager.Roles
                .Where(r => roleIds.Contains(r.Id))
                .Select(r => r.Name)
                .ToListAsync();

            // 添加新角色
            if (roleNames.Any())
            {
                var result = await _userManager.AddToRolesAsync(user, roleNames);

                return result.Succeeded;
            }
            return false;
        }
        #endregion

        #region 获取用户权限列表

        /// <summary>
        /// 获取用户权限列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<string>> GetGrantedPermissionsAsync()
        {
            var allPermissions = await _permissionDefinitionManager.GetPermissionsAsync();
            // 如果是Host Admin，直接返回全部权限
            if (CurrentUser.UserName == "admin" && CurrentTenant.Id == null)
            {
                return allPermissions.Select(p => p.Name).ToList();
            }
            if (CurrentUser.UserName == "admin" && CurrentTenant.Id != null)
            {
                // ⚠️ 租户 admin 的“全部权限”不等于 Host 全部权限
                // 需要过滤掉 Host-only 权限
                var tenantPermissions = allPermissions
                    .Where(p => p.MultiTenancySide.HasFlag(MultiTenancySides.Tenant))
                    .Select(p => p.Name)
                    .ToList();

                return tenantPermissions;
            }

            var grantedPermissions = new List<string>();

            var permissions = await _permissionDefinitionManager.GetPermissionsAsync();

            Logger.LogInformation("CurrentUser: {0}, TenantId: {1}, Roles: {2}",CurrentUser.Id,CurrentTenant.Id,string.Join(",", CurrentUser.Roles));
            //var granted = await _permissionChecker.IsGrantedAsync("member:group:create");
            foreach (var permission in permissions)
            {
                if (await _permissionChecker.IsGrantedAsync(permission.Name))
                {
                    grantedPermissions.Add(permission.Name);
                }
            }

            return grantedPermissions;
        }
        #endregion

        #region 给角色分配权限
        /// <summary>
        /// 给角色分配权限
        /// </summary>
        /// <param name="roleId">角色Id</param>
        /// <param name="permissionNames">权限名称列表</param>
        public async Task AssignPermissionsToRoleAsync(Guid roleId, List<string> permissionNames, bool? shouldOverride = false)
        {
            using (_dataFilter.Disable<IMultiTenant>())
            {
                var role =await _roleManager.GetByIdAsync(roleId);
                // Step 1：获取角色当前权限
                var currentPermissions = await _rolePermissionAppService.GetAsync("R", role.Name);

                // Step 2：如果需要全量覆盖，则先构造清空权限的列表
                var permissionUpdateList = new List<UpdatePermissionDto>();

                if (shouldOverride.HasValue && shouldOverride.Value)
                {
                    // 先将当前所有权限全部置为未授权
                    permissionUpdateList.AddRange(
                        currentPermissions.Groups.Select(p => new UpdatePermissionDto
                        {
                            Name = p.Name,
                            IsGranted = false
                        })
                    );
                }

                // Step 3：加入新的权限（全部设为 true）
                permissionUpdateList.AddRange(
                    permissionNames.Select(p => new UpdatePermissionDto
                    {
                        Name = p,
                        IsGranted = true
                    })
                );

                // Step 4：提交更新
                var updateInput = new UpdatePermissionsDto
                {
                    Permissions = permissionUpdateList.ToArray()
                };

                await _rolePermissionAppService.UpdateAsync("R", role.Name, updateInput);
            }
        }
        #endregion

        #region 获取角色拥有的权限列表
        /// <summary>
        /// 获取角色拥有的权限列表
        /// </summary>
        public async Task<List<string>> GetRolePermissionsAsync(Guid roleId)
        {
            var permissionResult = await _rolePermissionAppService.GetAsync("R", roleId.ToString());

            var grantedPermissions = new List<string>();

            foreach (var group in permissionResult.Groups)
            {
                foreach (var permission in group.Permissions)
                {
                    if (permission.IsGranted)
                    {
                        grantedPermissions.Add(permission.Name);
                    }
                }
            }

            return grantedPermissions;
        }
        #endregion

        #endregion

        #region Uitily
        /// <summary>
        /// 生成权限树
        /// </summary>
        private PermissionDto BuildTreeData(List<PermissionGroupDto> input)
        {
            var result = new PermissionDto();


            var permissions = new List<PermissionTreeDto>();

            foreach (var group in input)
            {
                if (_permissionOptions.IsExclude(group.Name)) continue;

                // 获取分组信息
                var groupPermission = new PermissionTreeDto
                {
                    Key = group.Name,
                    Title = group.Name == "AbpIdentity"
                        ? L[$"Permission:SystemManagement"]
                        : group.DisplayName
                };
                if (group.Permissions.Any(p => p.IsGranted == true && p.Name.StartsWith(group.Name)))
                {
                    result.Grants.Add(group.Name);
                }
                // 获取所有已授权和未授权权限集合
                foreach (var item in group.Permissions)
                {
                    if (_permissionOptions.IsExclude(item.Name)) continue;

                    result.AllGrants.Add(item.Name);
                    if (item.IsGranted)
                    {
                        result.Grants.Add(item.Name);
                    }
                    //else
                    //{
                    //    // 只要没有授权的，就移除顶级的分组
                    //    result.Grants.Remove(group.Name);
                    //    result.Grants.Remove(item.ParentName);
                    //}
                }

                // 递归菜单
                var childTreeMenu = RecursionMenu(group.Permissions, null);

                groupPermission.Children.AddRange(childTreeMenu.Children);

                permissions.Add(groupPermission);
            }


            result.Permissions = permissions;
            return result;
        }


        /// <summary>
        /// 递归菜单
        /// </summary>
        private PermissionTreeDto RecursionMenu(List<PermissionGrantInfoDto> permissionGrantInfoDtos,
            string parentName)
        {
            var tree = new PermissionTreeDto();
            var permissions = permissionGrantInfoDtos
                .Where(e => e.ParentName == parentName && !_permissionOptions.IsExclude(e.Name)).ToList();
            foreach (var item in permissions)
            {
                var child = new PermissionTreeDto
                {
                    Key = item.Name,
                    Title = item.DisplayName
                };
                child.Children.AddRange(RecursionMenu(permissionGrantInfoDtos, item.Name).Children);
                tree.Children.Add(child);
            }

            return tree;
        }

        #endregion
    }
}
