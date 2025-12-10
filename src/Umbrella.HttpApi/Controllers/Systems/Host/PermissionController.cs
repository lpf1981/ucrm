using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp.Localization;
using Umbrella.Models.Systems.Host;
using Umbrella.Systems;
using Volo.Abp.Authorization.Permissions;
using Microsoft.Extensions.Localization;
using Volo.Abp.Application.Dtos;
using StackExchange.Redis;

namespace Umbrella.Controllers.Systems.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/systems/[controller]/[action]")]
    public class PermissionController : UmbrellaController
    {
        #region Fileds
        private readonly IRolePermissionAppService _rolePermissionAppService;
        private readonly IRoleMenuAppService _roleMenuAppService;
        private readonly IMenusAppService _menusAppService;
        private readonly IPermissionDefinitionManager _permissionDefinitionManager;
        private readonly IStringLocalizerFactory _localizerFactory;
        #endregion

        #region Constructor
        public PermissionController(
                                    IRolePermissionAppService rolePermissionAppService,
                                    IRoleMenuAppService roleMenuAppService,
                                    IMenusAppService menusAppService,
                                    IPermissionDefinitionManager permissionDefinitionManager,
                                    IStringLocalizerFactory localizerFactory)
        {
            _rolePermissionAppService = rolePermissionAppService;
            _roleMenuAppService = roleMenuAppService;
            _menusAppService = menusAppService;
            _permissionDefinitionManager = permissionDefinitionManager;
            _localizerFactory = localizerFactory;
        }
        #endregion

        #region Methods

        #region 获取角色权限

        /// <summary>
        /// 获取角色权限
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("get-tree")]
        [SwaggerOperation(summary: "获取角色权限", Tags = new[] { "Permissions" })]
        public async Task<Result<PermissionDto>> GetPermissionAsync([FromBody] GetPermissionDto input)
        {
            var result = await _rolePermissionAppService.GetPermissionAsync(input);

            return Result<PermissionDto>.Success(result);
        }
        #endregion

        #region 获得角色拥有的菜单编号

        /// <summary>
        /// 获得角色拥有的菜单编号
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("list-role-menus")]
        public async Task<Result<List<Guid>>> GetRoleMenuList(Guid roleId)
        {
            var result = await _roleMenuAppService.GetRoleMenuListByRoleId(roleId);

            return Result<List<Guid>>.Success(result);
        }
        #endregion

        #region 赋予角色菜单

        /// <summary>
        /// 赋予角色菜单
        /// </summary>
        /// <param name="RequestBody"></param>
        /// <param name="reqVO"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("assign-role-menu")]
        public async Task<Result<bool>> AssignRoleMenu([FromBody] PermissionAssignRoleMenuRequest input)
        {
            // 开启多租户的情况下，需要过滤掉未开通的菜单
            var ids = await _menusAppService.FilterTenantMenu((int)MenuScopeTypes.HostManage, input.MenuIds);

            // 执行菜单的分配
            await _roleMenuAppService.AssignRoleMenu(input.RoleId, input.MenuIds);

            var permission = await _menusAppService.GetListAsync(input.MenuIds, null, null);
            await _rolePermissionAppService.AssignPermissionsToRoleAsync(input.RoleId, permission.Where(c => !string.IsNullOrEmpty(c.Permission)).Select(c => c.Permission).ToList(), true);
            return Result<bool>.Success(true);
        }
        #endregion

        #region 赋予角色数据权限

        /// <summary>
        /// 赋予角色数据权限
        /// </summary>
        [HttpPost]
        [ActionName("assign-role-data-scope")]
        public async Task<Result<bool>> AssignRoleDataScope([FromBody] PermissionAssignRoleDataScopeRequest input)
        {
            await _roleMenuAppService.AssignRoleDataScope(input.RoleId, input.DataScope, input.DataScopeDeptIds);
            return Result<bool>.Success(true);
        }
        #endregion

        #region 获得管理员拥有的角色编号列表

        /// <summary>
        /// 获得管理员拥有的角色编号列表
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("list-user-roles")]
        public async Task<Result<List<Guid>>> GetListAdminRoles([FromQuery] Guid userId)
        {
            var result = await _rolePermissionAppService.GetUserRoleIdListByUserId(userId);
            return Result<List<Guid>>.Success(result);
        }
        #endregion

        #region 赋予用户角色
        /// <summary>
        /// 赋予用户角色
        /// </summary>
        /// <param name="RequestBody"></param>
        /// <param name="reqVO"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("assign-user-role")]
        public async Task<Result<bool>> AssignUserRole([FromBody] PermissionAssignUserRoleRequest input)
        {
            var result = await _rolePermissionAppService.AssignUserRole(input.UserId, input.RoleIds);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 获取权限树
        [HttpGet]
        [ActionName("get-all-permissions")]
        public async Task<Result<List<PermissionTreeNodeVO>>> GetAllPermissionsTreeAsync()
        {
            var groups = await _permissionDefinitionManager.GetGroupsAsync();
            var result = new List<PermissionTreeNodeVO>();

            foreach (var group in groups)
            {
                // 只取顶级权限（没有 Parent 的）
                var topPermissions = group.Permissions.Where(p => p.Parent == null);

                foreach (var permission in topPermissions)
                {
                    result.Add(BuildTree(permission, group.Name));
                }
            }

            return Result<List<PermissionTreeNodeVO>>.Success(result);
        }
        #endregion

        #endregion

        #region Uility
        private PermissionTreeNodeVO BuildTree(PermissionDefinition permission, string groupName)
        {
            var node = new PermissionTreeNodeVO
            {
                Id = permission.Name,
                Name = permission.Name,
                ParentId = permission.Parent?.Name,
                DisplayName = permission.DisplayName.Localize(_localizerFactory), // 已本地化
                GroupName = groupName,
                Scope = (int)permission.MultiTenancySide,
                Status = permission.IsEnabled ? 1 : 0,
            };

            foreach (var child in permission.Children)
            {
                node.Children.Add(BuildTree(child, groupName));
            }

            return node;
        }
        #endregion


    }
}
