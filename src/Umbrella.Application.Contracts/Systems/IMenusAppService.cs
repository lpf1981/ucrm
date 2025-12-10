using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    public interface IMenusAppService : IApplicationService
    {
        /// <summary>
        /// 创建菜单
        /// </summary>
        /// <param name="input">菜单信息</param>
        /// <returns>创建出来的菜单编号</returns>

        Task<Guid> InsertAsync(CreateMenusDto input);

        /// <summary>
        /// 更新菜单
        /// </summary>
        /// <param name="input">菜单信息</param>
        /// <returns>成功返回:true，否则:false</returns>
        Task<bool> UpdateAsync(MenusDto input);

        /// <summary>
        /// 删除菜单
        /// </summary>
        /// <param name="input">菜单信息</param>
        /// <returns>成功返回:true，否则:false</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获得所有菜单列表
        /// </summary>
        /// <returns>菜单列表</returns>
        Task<List<MenusDto>> GetListAsync();

        /// <summary>
        /// 基于租户，筛选菜单列表
        /// 注意，如果是系统租户，返回的还是全菜单
        /// </summary>
        /// <param name="reqVO">筛选条件请求</param>
        /// <returns>菜单列表</returns>
        Task<List<MenusDto>> GetMenuListByTenant(MenuRequestDto reqVO);

        /// <summary>
        /// 筛选菜单列表
        /// </summary>
        /// <param name="reqVO">筛选条件请求</param>
        /// <returns>菜单列表</returns>
        Task<List<MenusDto>> GetListAsync(MenuRequestDto reqVO);

        /// <summary>
        /// 获得权限对应的菜单编号数组
        /// </summary>
        /// <param name="permission">权限标识</param>
        /// <returns>数组</returns>
        Task<List<Guid>> GetMenuIdListByPermissionFromCache(string permission);

        /// <summary>
        /// 获得菜单
        /// </summary>
        /// <param name="id">菜单编号</param>
        /// <returns>菜单</returns>
        Task<MenusDto> GetAsync(Guid id);

        /// <summary>
        /// 获得菜单数组
        /// </summary>
        /// <param name="ids">菜单编号数组</param>
        /// <returns>菜单数组</returns>
        Task<List<MenusDto>> GetListAsync(List<Guid> ids,MenuTypes? type, MenuScopeTypes? scopeType);

        /// <summary>
        /// 获得菜单数组
        /// </summary>
        /// <param name="ids">菜单编号数组</param>
        /// <returns>菜单数组</returns>
        Task<List<MenusDto>> GetListAsync(MenuTypes? type, MenuScopeTypes? scopeType);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<MenusDto>> GetPagedListAsync(PagedMenusDto input);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="menuList"></param>
        /// <returns></returns>
        List<MenusDto>? FilterDisableMenus(List<MenusDto> menuList);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="menuIds"></param>
        /// <returns></returns>
        Task<List<Guid>> FilterTenantMenu(int scopeType, List<Guid> menuIds);
    }
}
