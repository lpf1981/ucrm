using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Tools;
using Umbrella.Users;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Caching;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Systems
{
    [RemoteService(IsEnabled = false)]
    public class MenusAppService : ApplicationService, IMenusAppService
    {
        #region Fields
        private readonly IMenusRepository _menusRepository;
        private readonly IRoleMenuRepository _roleMenuRepository;
        private readonly ITenantPackageRepository _tenantPackageRepository;
        private readonly IDistributedCache<List<Menus>> _distributedListCache;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public MenusAppService(
            IMenusRepository menusRepository,
            IRoleMenuRepository roleMenuRepository,
            ITenantPackageRepository tenantPackageRepository,
            IDistributedCache<List<Menus>> distributedListCache)
        {
            _menusRepository = menusRepository;
            _roleMenuRepository = roleMenuRepository;
            _tenantPackageRepository = tenantPackageRepository;
            _distributedListCache = distributedListCache;
        }
        #endregion

        #region Methods

        #region 删除菜单

        /// <summary>
        /// 删除菜单
        /// </summary>
        /// <param name="id">菜单ID</param>
        /// <returns>成功返回:true,否则:false</returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> DeleteAsync(Guid id)
        {
            // 校验是否还有子菜单
            if (await _menusRepository.SelectCountByParentId(id) > 0)
            {
                throw new Exception("MENU_EXISTS_CHILDREN");
            }
            // 校验删除的菜单是否存在
            if (!await _menusRepository.IsExist(id))
            {
                throw new Exception("MENU_NOT_EXISTS");
            }
            try
            {
                // 标记删除
                await _menusRepository.DeleteAsync(id);
                // 删除授予给角色的权限
                await _roleMenuRepository.DeleteListByMenuId(id);
                return true;
            }
            catch
            {
                return false;
            }

        }
        #endregion

        #region 根据ID获取数据

        /// <summary>
        /// 根据ID获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<MenusDto> GetAsync(Guid id)
        {
            var result = await _menusRepository.GetAsync(id);

            return ObjectMapper.Map<Menus, MenusDto>(result);
        }
        #endregion

        #region 获取全部菜单

        /// <summary>
        /// 获取全部菜单
        /// </summary>
        /// <returns></returns>
        public async Task<List<MenusDto>> GetListAsync()
        {
            var list = await GetMenuCache();
            return ObjectMapper.Map<List<Menus>, List<MenusDto>>(list);
        }
        #endregion

        #region 获取指定列表

        /// <summary>
        /// 获取指定列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<List<MenusDto>> GetListAsync(MenuRequestDto input)
        {
            var list = await _menusRepository.GetListAsync(input.Name, input.MenuType, input.ScopeType, input.Status);

            return ObjectMapper.Map<List<Menus>, List<MenusDto>>(list);
        }
        #endregion

        #region 分页获取列表

        /// <summary>
        /// 分页获取列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<PagedResultDto<MenusDto>> GetPagedListAsync(PagedMenusDto input)
        {
            var result = await _menusRepository.GetPagedListAsync(input.Name, input.MenuType, input.MenuScopeType, input.Status, input.Sorting, input.MaxResultCount, input.SkipCount, false);

            // 分页
            var list = ObjectMapper.Map<List<Menus>, List<MenusDto>>(result.Items);

            return new PagedResultDto<MenusDto>(result.TotalCount, list);
        }
        #endregion

        #region 获取数据列表

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<MenusDto>> GetListAsync(List<Guid> ids, MenuTypes? type, MenuScopeTypes? scopeType)
        {
            var list = await _menusRepository.GetListAsync(ids, type, scopeType);
            return ObjectMapper.Map<List<Menus>, List<MenusDto>>(list);
        }
        #endregion

        #region 获得菜单数组
        /// <summary>
        /// 获得菜单数组
        /// </summary>
        /// <param name="ids">菜单编号数组</param>
        /// <returns>菜单数组</returns>
        public async Task<List<MenusDto>> GetListAsync(MenuTypes? type, MenuScopeTypes? scopeType)
        {
            var list = await _menusRepository.GetListAsync(type, scopeType);
            return ObjectMapper.Map<List<Menus>, List<MenusDto>>(list);
        }
        #endregion

        #region 获取列表 
        public Task<List<Guid>> GetMenuIdListByPermissionFromCache(string permission)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region 过滤掉不可用菜单

        /// <summary>
        /// 过滤掉不可用菜单
        /// </summary>
        /// <param name="menuList"></param>
        /// <returns></returns>
        public List<MenusDto>? FilterDisableMenus(List<MenusDto> menuList)
        {
            if (!menuList.Any())
            {
                return null;
            }
            var menuMap = CommonHelper.ConvertMap(menuList, menu => menu.Id);

            // 遍历 menu 菜单，查找不是禁用的菜单，添加到 enabledMenus 结果
            List<MenusDto> enabledMenus = new List<MenusDto>();
            List<Guid> disabledMenuCache = new List<Guid>(); // 存下递归搜索过被禁用的菜单，防止重复的搜索
            foreach (var menu in menuList)
            {
                if (IsMenuDisabled(menu, menuMap, disabledMenuCache))
                {
                    continue;
                }
                enabledMenus.Add(menu);
            }
            return enabledMenus;
        }
        #endregion

        #region 过滤掉不可用菜单
        public async Task<List<Guid>> FilterTenantMenu(int scopeType,  List<Guid> menuIds)
        {
            var list = (await GetMenuCache()).Where(c=>c.MenuScopeType == scopeType && c.Status == (int)CommonStatusTypes.Enable);
            List<Guid> ids = new List<Guid>();
            foreach (var m in list)
            {
                if (menuIds.Contains(m.Id))
                {
                    ids.Add(m.Id);
                }
            }
            return ids;
        }
        #endregion

        #region 获取租户的菜单

        /// <summary>
        /// 获取租户的菜单
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<List<MenusDto>> GetMenuListByTenant(MenuRequestDto input)
        {
            var list = await GetListAsync(input);
            var menus = list.Select(c => c.Id).ToList();
            var tenant = CurrentTenant;
            var menuIds = await HandleTenantMenu();
            list.RemoveAll(menu => !menuIds.Contains(menu.Id));
            return list;
        }
        #endregion

        #region 创建菜单
        /// <summary>
        /// 创建菜单
        /// </summary>
        /// <param name="input">菜单信息</param>
        /// <returns>创建出来的菜单编号</returns>
        public async Task<Guid> InsertAsync(CreateMenusDto input)
        {
            if (await _menusRepository.ValidateParentRoot(input.ParentId, null) > 0)
            {
                throw new Exception("");
            }

            // 校验菜单（自己）
            if (await _menusRepository.Validate(input.ParentId, input.Name, null, input.MenuScopeType) > 0) throw new Exception("");

            // 插入数据库
            var menu = ObjectMapper.Map<CreateMenusDto, Menus>(input);
            InitMenuProperty(menu);
            var result = await _menusRepository.InsertAsync(menu);
            // 返回
            return result.Id;
        }
        #endregion

        #region  更新菜单

        /// <summary>
        /// 更新菜单
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> UpdateAsync(MenusDto input)
        {
            // 校验更新的菜单是否存在
            var entity =await _menusRepository.FirstOrDefaultAsync(c => c.Id == input.Id);
            if (entity == null)
            {
                throw new Exception("MENU_NOT_EXISTS");
            }
            // 校验父菜单存在
            if (await _menusRepository.ValidateParentRoot(input.ParentId, input.Id) > 0) throw new Exception("PARENT_MENU_NOT_EXISTS");
            // 校验菜单（自己）
            if (await _menusRepository.Validate(input.ParentId, input.Name, input.Id, input.MenuScopeType) > 0) throw new Exception("MENU_NOT_EXISTS");

            // 更新到数据库
            var menu = ObjectMapper.Map(input, entity);
            InitMenuProperty(menu);
            var result = await _menusRepository.UpdateAsync(menu);
            return result.Id == input.Id;
        }
        #endregion

        #region 工作组分配菜单

        /// <summary>
        /// 工作组分配菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="menuIds"></param>
        /// <returns></returns>
        public async Task AssignRoleMenu(Guid roleId, List<Guid> menuIds)
        {
            // 获得角色拥有菜单编号
            var roleMenu = await _roleMenuRepository.GetListByRoleId(roleId);
            var roleMenuIds = roleMenu.Select(c => c.Id);

            // 计算新增和删除的菜单编号
            var createMenuIds = menuIds.Except(roleMenuIds).ToList();
            var deleteMenuIds = roleMenuIds.Except(menuIds).ToList();
            // 执行新增和删除。对于已经授权的菜单，不用做任何处理
            if (createMenuIds != null && createMenuIds.Count > 0)
            {
                var list = createMenuIds.Select(c => new RoleMenu { RoleId = roleId, MenuId = c, TenantId = CurrentTenant.Id });
                await _roleMenuRepository.InsertManyAsync(list);
            }
            if (deleteMenuIds != null && deleteMenuIds.Count > 0)
            {

                await _roleMenuRepository.DeleteListByRoleIdAndMenuIds(roleId, deleteMenuIds);
            }
        }
        #endregion

        #endregion

        #region Utility

        private async Task<List<Menus>> GetMenuCache()
        {
            //准备数据
            var result = await _menusRepository.GetListAsync(false, default);
            return result;
        }
        private void InitMenuProperty(Menus menu)
        {
            // 菜单为按钮类型时，无需 component、icon、path 属性，进行置空
            if ((int)MenuTypes.Button == menu.MenuType)
            {
                menu.Component = "";
                menu.ComponentName = "";
                menu.Icon = "";
                menu.Path = "";
            }
        }

        private async Task<List<Guid>> HandleTenantMenu()
        {

            List<Guid> menuIds = new List<Guid>();
            if (CurrentUser == null || !CurrentUser.Id.HasValue)
            {
                return menuIds;
            }
            // 获得租户，然后获得菜单
            if (CurrentUser != null && CurrentUser.TenantId == null)
            { // 系统租户，菜单是全量的
                menuIds = (await _menusRepository.GetListAsync()).Select(c => c.Id).ToList();
            }
            else
            {
                var package = await _tenantPackageRepository.GetPackageIdForTenant(CurrentUser.TenantId.Value);
                if (package != null)
                {
                    menuIds = package.MenuIds.Split(",").Where(c => Guid.TryParse(c, out Guid result)).Select(part => Guid.Parse(part.Trim())).ToList();
                }
            }
            // 执行处理器
            return menuIds;
        }

        private bool IsMenuDisabled(MenusDto node, Dictionary<Guid, MenusDto> menuMap, List<Guid> disabledMenuCache)
        {
            // 如果已经判定是禁用的节点，直接返回
            if (disabledMenuCache.Contains(node.Id))
            {
                return true;
            }

            // 1. 先判断自身是否禁用
            if ((int)CommonStatusTypes.Disable == node.Status)
            {
                disabledMenuCache.Add(node.Id);
                return true;
            }

            // 2. 遍历到 parentId 为根节点，则无需判断
            var parentId = node.ParentId;
            if (parentId == null || parentId == Guid.Empty)
            {
                return false;
            }

            // 3. 继续遍历 parent 节点
            if (!menuMap.TryGetValue(parentId.Value, out var parent) || IsMenuDisabled(parent, menuMap, disabledMenuCache))
            {
                disabledMenuCache.Add(node.Id);
                return true;
            }

            return false;
        }

        #endregion
    }
}
