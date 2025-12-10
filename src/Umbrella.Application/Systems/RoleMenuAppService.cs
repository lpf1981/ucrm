using Aop.Api.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Users;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.TenantManagement;

namespace Umbrella.Systems
{
    [RemoteService(IsEnabled = false)]
    public class RoleMenuAppService : ApplicationService, IRoleMenuAppService
    {
        #region Fileds
        private readonly IRoleMenuRepository _roleMenuRepository;
        #endregion

        #region Constructor

        public RoleMenuAppService(
            IRoleMenuRepository roleMenuRepository)
        {
            _roleMenuRepository = roleMenuRepository;
        }
        #endregion

        #region Methods

        #region 删除菜单和组的关联

        /// <summary>
        /// 删除菜单和组的关联
        /// </summary>
        /// <param name="menuId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteListByMenuId(Guid menuId)
        {
            try {
                await _roleMenuRepository.DeleteListByMenuId(menuId);
                return true;
            }
            catch {
                return false;
            }
        }
        #endregion

        #region 删除组关联的菜单

        /// <summary>
        /// 删除组关联的菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteListByRoleId(Guid roleId)
        {
            try {
                await _roleMenuRepository.DeleteListByRoleId(roleId);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region 删除指定的组下面关联的指定菜单

        /// <summary>
        /// 删除指定的组下面关联的指定菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="menuIds"></param>
        /// <returns></returns>
        public async Task<bool> DeleteListByRoleIdAndMenuIds(Guid roleId, List<Guid> menuIds)
        {
            try {
                await _roleMenuRepository.DeleteListByRoleIdAndMenuIds(roleId,menuIds);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region 删除指定租户下全部数据
        /// <summary>
        /// 删除指定租户下全部数据
        /// </summary>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteListByTenant(Guid tenantId)
        {
            try
            {
                await _roleMenuRepository.DeleteAsync(c=>c.TenantId == tenantId);
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region 获取菜单和组的关联

        /// <summary>
        /// 获取菜单和组的关联
        /// </summary>
        /// <param name="menuId"></param>
        /// <returns></returns>
        public async Task<List<RoleMenuDto>> GetListByMenuId(Guid menuId)
        {
            var list =await _roleMenuRepository.GetListByMenuId(menuId);
            return ObjectMapper.Map<List<RoleMenu>, List<RoleMenuDto>>(list);
        }
        #endregion

        #region 获取组关联的菜单

        /// <summary>
        /// 获取组关联的菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<List<RoleMenuDto>> GetListByRoleId(Guid roleId)
        {
            var list = await _roleMenuRepository.GetListByRoleId(roleId);
            return ObjectMapper.Map<List<RoleMenu>, List<RoleMenuDto>>(list);
        }
        #endregion

        #region 获取组关联的菜单

        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleIds"></param>
        /// <returns></returns>
        public async Task<List<RoleMenuDto>> GetListByRoleIds(List<Guid> roleIds)
        {
            var list = await _roleMenuRepository.GetListByRoleIds(roleIds);
            return ObjectMapper.Map<List<RoleMenu>, List<RoleMenuDto>>(list);
        }
        #endregion

        #region 获取关联到组下面的菜单ID

        /// <summary>
        /// 获取关联到组下面的菜单ID
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<List<Guid>> GetRoleMenuListByRoleId(Guid roleId)
        {
            var list =( await _roleMenuRepository.GetQueryableAsync()).Where(c=>c.RoleId ==roleId).Select(c=>c.MenuId).ToList();
            return list;
        }
        #endregion

        #region 执行菜单的分配

        /// <summary>
        /// 执行菜单的分配
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="menuIds"></param>
        /// <returns></returns>
        public async Task AssignRoleMenu(Guid roleId, List<Guid> menuIds)
        {
            // 获取数据库中已有的菜单 ID
            var dbMenuIds =(await _roleMenuRepository.GetListByRoleId(roleId)).Select(rm => rm.MenuId).ToList();

            // 处理空值
            var menuIdList = menuIds ?? new List<Guid>();

            // 计算新增和删除的菜单 ID
            var createMenuIds = menuIdList.Except(dbMenuIds).ToList();
            var deleteMenuIds = dbMenuIds.Except(menuIdList).ToList();

            // 插入新增的菜单授权
            if (createMenuIds.Any())
            {
                var newRoleMenus = createMenuIds.Select(menuId => new RoleMenu
                {
                    RoleId = roleId,
                    MenuId = menuId,
                    TenantId = CurrentTenant.Id
                }).ToList();

               await _roleMenuRepository.InsertManyAsync(newRoleMenus);
            }

            // 删除已移除的菜单授权
            if (deleteMenuIds.Any())
            {
              await _roleMenuRepository.DeleteListByRoleIdAndMenuIds(roleId, deleteMenuIds);
            }
        }
        #endregion

        #region 设置角色的数据权限

        /// <summary>
        /// 设置角色的数据权限
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        public async Task AssignRoleDataScope(Guid roleId, int dataScope, List<Guid> dataScopeDeptIds)
        {
        
        }
        #endregion

        #endregion
    }
}
