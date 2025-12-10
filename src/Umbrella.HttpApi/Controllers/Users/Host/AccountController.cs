using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Account.Localization;
using Umbrella.Users;
using System.Threading.Tasks;
using Umbrella.Models.Users;
using Umbrella.Systems;
using System.Linq;
using System.Collections.Generic;
using Umbrella.Enums;
using System;
using LiteDB;
using Microsoft.Extensions.Logging;

namespace Umbrella.Controllers.Users.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/users/[controller]/[action]")]
    public class AccountController : UmbrellaController
    {
        #region Fileds
        private readonly IAccountAppService _accountAppService;
        private readonly IUserAppService _userAppService;
        private readonly IRoleMenuAppService _roleMenuAppService;
        private readonly IMenusAppService _menusAppService;
        private readonly IRolePermissionAppService _rolePermissionAppService;
        #endregion

        #region Constructor
        public AccountController(
             IAccountAppService accountAppService,
             IUserAppService userAppService,
             IRoleMenuAppService roleMenuAppService,
             IMenusAppService menusAppService,
             IRolePermissionAppService rolePermissionAppService)
        {
            LocalizationResource = typeof(AccountResource);

            _accountAppService = accountAppService;
            _userAppService = userAppService;
            _roleMenuAppService = roleMenuAppService;
            _menusAppService = menusAppService;
            _rolePermissionAppService = rolePermissionAppService;

        }
        #endregion

        #region Methods

        #region 登录

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="login"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("login")]
        public new async Task<Result<LoginOutputDto>> Loginas([FromBody] LoginInputDto login)
        {

            var result = await _accountAppService.Login(login);

            return Result<LoginOutputDto>.Success(result);
        }
        #endregion

        #region 登出

        /// <summary>
        /// 登出
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ActionName("logout")]
        public virtual async Task<Result<bool>> Logout()
        {
            return Result<bool>.Success(true);
        }
        #endregion

        #region 获取权限

        /// <summary>
        /// 获取权限
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-permission-info")]
        public async Task<Result<UserInfoModel>> GetPermissionInfo()
        {
            if (CurrentUser == null || CurrentUser.Id == null)
            {
                return Result<UserInfoModel>.Error(L[""]);
            }
            // 1.1 获得用户信息
            var user = await _userAppService.GetAsync(CurrentUser.Id.Value);
            // 1.2 获得角色列表
            UserInfoModel model = new UserInfoModel();
            model.Roles = CurrentUser.Roles;
            model.Permissions = await _rolePermissionAppService.GetGrantedPermissionsAsync();
            //model.Permissions = permess.ToList();
            // 1.3 获得菜单列表
            var roles = await _userAppService.GetRoleByUserIdAsync(CurrentUser.Id.Value);
            List<MenusDto> menuList = await _menusAppService.GetListAsync(null, MenuScopeTypes.HostManage);

            var parent = menuList.Where(c => c.ParentId == null && (c.MenuType == (int)MenuTypes.Memu || c.MenuType == (int)MenuTypes.Dir)).ToList();
            List<RouteRaw> list = new List<RouteRaw>();
            foreach (var menu in parent)
            {

                var m = new RouteRaw
                {
                    Component = menu.Component,
                    ComponentName = menu.ComponentName,
                    AlwaysShow = menu.AlwaysShow,
                    Icon = menu.Icon,
                    KeepAlive = menu.KeepAlive,
                    Name = menu.Name,
                    ParentId = menu.ParentId == null ? Guid.Empty : menu.ParentId.Value,
                    Path = menu.Path,
                    Visible = menu.Visible,
                };
                var tree = RecursionMenu(menuList, menu.Id);
                if (tree != null && tree.Children != null && tree.Children.Count > 0)
                {
                    m.Children = new List<RouteRaw>();
                    m.Children.AddRange(tree.Children);
                }
                list.Add(m);
            }

            model.Menus = list;

            model.User = new UserModel
            {
                Id = user.Id,
                Nickname = user.Name
            };
            // 2. 拼接结果返回
            return Result<UserInfoModel>.Success(model);
        }
        #endregion

        [HttpGet]
        public async Task Rest()
        {
            await _userAppService.ResetTenantAdminPassword(Guid.Parse("3a101e7a-26e6-b739-a1a8-5d837e7a31f5"));
        }
        #endregion

        #region Utility
        private RouteRaw RecursionMenu(List<MenusDto> infoDtos, Guid parentId)
        {
            var tree = new RouteRaw();
            tree.Children = new List<RouteRaw>();
            var parents = infoDtos
                .Where(c => c.ParentId == parentId && (c.MenuType == (int)MenuTypes.Memu || c.MenuType == (int)MenuTypes.Dir)).ToList();
            foreach (var item in parents)
            {
                var child = new RouteRaw
                {
                    Component = item.Component,
                    ComponentName = item.ComponentName,
                    AlwaysShow = item.AlwaysShow,
                    Icon = item.Icon,
                    KeepAlive = item.KeepAlive,
                    Name = item.Name,
                    ParentId = item.ParentId == null ? Guid.Empty : item.ParentId.Value,
                    Path = item.Path,
                    Visible = item.Visible,

                };
                var rem = RecursionMenu(infoDtos, item.Id).Children;
                if (rem != null && rem.Count > 0)
                {
                    child.Children = new List<RouteRaw>();
                    child.Children.AddRange(RecursionMenu(infoDtos, item.Id).Children);
                }

                tree.Children.Add(child);
            }

            return tree;
        }
        #endregion
    }
}
