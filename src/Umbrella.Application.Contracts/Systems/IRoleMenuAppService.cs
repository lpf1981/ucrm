using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    public interface IRoleMenuAppService : IApplicationService
    {
        /// <summary>
        /// 获取组关联的菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        Task<List<RoleMenuDto>> GetListByRoleId(Guid roleId);

        /// <summary>
        /// 获取组关联的菜单
        /// </summary>
        /// <param name="roleIds"></param>
        /// <returns></returns>
        Task<List<RoleMenuDto>> GetListByRoleIds(List<Guid> roleIds);

        /// <summary>
        /// 获取菜单和组的关联
        /// </summary>
        /// <param name="menuId"></param>
        /// <returns></returns>
        Task<List<RoleMenuDto>> GetListByMenuId(Guid menuId);

        /// <summary>
        /// 删除指定的组下面关联的指定菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="menuIds"></param>
        /// <returns></returns>
        Task<bool> DeleteListByRoleIdAndMenuIds(Guid roleId, List<Guid> menuIds);

        /// <summary>
        /// 删除指定租户下全部数据
        /// </summary>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        Task<bool> DeleteListByTenant(Guid tenantId);

        /// <summary>
        /// 删除菜单和组的关联
        /// </summary>
        /// <param name="menuId"></param>
        /// <returns></returns>
        Task<bool> DeleteListByMenuId(Guid menuId);

        /// <summary>
        /// 删除组关联的菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        Task<bool> DeleteListByRoleId(Guid roleId);

        /// <summary>
        /// 获取关联到组下面的菜单ID
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        Task<List<Guid>> GetRoleMenuListByRoleId(Guid roleId);

        /// <summary>
        /// 执行菜单的分配
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="menuIds"></param>
        /// <returns></returns>
        Task AssignRoleMenu(Guid roleId, List<Guid> menuIds);

        /// <summary>
        /// 设置角色的数据权限
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        Task AssignRoleDataScope(Guid roleId, int dataScope, List<Guid> dataScopeDeptIds);

    }
}
