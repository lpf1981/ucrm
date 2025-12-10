using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Account.Localization;
using Umbrella.Users;
using System.Threading.Tasks;
using Umbrella.Models.Users;
using Umbrella.Systems;
using System.Linq;
using Volo.Abp;
using System;
using System.Collections.Generic;
using Volo.Abp.Data;
using Umbrella.Enums;
using Volo.Abp.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Umbrella.Controllers.Users.Admin
{
    [RemoteService(false)]
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/users/[controller]/[action]")]
    public class AccountController : UmbrellaController
    {
        #region Fileds
        private readonly IAccountAppService _accountAppService;
        private readonly IUserAppService _userAppService;
        private readonly IRoleMenuAppService _roleMenuAppService;
        private readonly IMenusAppService _menusAppService;
        private readonly ICurrentUser _currentUser;
        private readonly IRolePermissionAppService _rolePermissionAppService;
        #endregion

        #region Constructor
        public AccountController(
             IAccountAppService accountAppService,
             IUserAppService userAppService,
             IRoleMenuAppService roleMenuAppService,
             IMenusAppService menusAppService,
             ICurrentUser currentUser,
             IRolePermissionAppService rolePermissionAppService)
        {
            LocalizationResource = typeof(AccountResource);
            _currentUser = currentUser;
            _accountAppService = accountAppService;
            _userAppService = userAppService;
            _roleMenuAppService = roleMenuAppService;
            _menusAppService = menusAppService;
            _rolePermissionAppService = rolePermissionAppService;
        }
        #endregion

        #region Methods

        [HttpPost]
        [ActionName("login")]
        public new async Task<Result<LoginOutputDto>> login([FromBody] LoginInputDto login)
        {
            try
            {
                Logger.LogInformation("Login called. CurrentTenant.Id={TenantId}, TenantName={TenantName}", CurrentTenant?.Id, CurrentTenant?.Name);

                if (string.IsNullOrEmpty(login.Username) || string.IsNullOrEmpty(login.TenantName))
                {
                    return Result<LoginOutputDto>.Error(L[""]);
                }
                var result = await _accountAppService.Login(login);

                return Result<LoginOutputDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<LoginOutputDto>.Error(ex.Message);
            }

        }

        [HttpPost]
        [ActionName("logout")]
        public virtual async Task<Result<bool>> Logout()
        {
            return Result<bool>.Success(true);
        }
        //private  string[] permess = { 
        //    "crm:product-category:create",
        //    "crm:product:create",
        //    "crm:product:export",
        //    "crm:product:update",
        //    "crm:product:delete",
        //    "crm:product-category:update",
        //    "crm:product-category:delete",
        //    "erp:product-category:create",
        //    "erp:product-category:update",
        //    "erp:product-category:delete",
        //    "erp:product:create",
        //    "erp:product:export",
        //    "erp:product:update",
        //    "erp:product:delete",
        //    "promotion:seckill-activity:update", 
        //    "mp:draft:delete",
        //    "crm:receivable-plan:create",
        //    "crm:contract:create",
        //    "crm:customer-limit-config:query",
        //    "system:dept:update",
        //    "bpm:model:deploy",
        //    "pay:merchant:delete",
        //    "infra:file-config:export",
        //    "system:mail-account:create",
        //    "infra:demo02-category:query",
        //    "member:level:update",
        //    "crm:receivable:delete",
        //    "promotion:banner:delete",
        //    "report:go-view-data:get-by-http",
        //    "member:group:delete",
        //    "system:dict:update",
        //    "crm:clue:delete",
        //    "trade:brokerage-user:update-bind-user",
        //    "system:sms-log:query",
        //    "trade:config:save",
        //    "product:brand:delete",
        //    "infra:api-error-log:update-status",
        //    "crm:customer-pool-config:update",
        //    "member:tag:delete",
        //    "trade:delivery:express:export",
        //    "system:mail-account:delete",
        //    "crm:receivable-plan:delete",
        //    "product:category:query",
        //    "pay:order:query",
        //    "system:menu:update",
        //    "bpm:form:query",
        //    "crm:customer-limit-config:create",
        //    "mp:draft:create",
        //    "promotion:combination-activity:query",
        //    "trade:delivery:pick-up-store:update",
        //    "product:brand:create",
        //    "mp:material:upload-temporary",
        //    "promotion:bargain-activity:update",
        //    "statistics:member:query",
        //    "crm:receivable:create",
        //    "promotion:banner:create",
        //    "promotion:combination-activity:close",
        //    "infra:api-error-log:export",
        //    "mp:material:upload-news-image",
        //    "pay:refund:update",
        //    "infra:job:create",
        //    "infra:demo02-category:create",
        //    "system:sms-template:send-sms",
        //    "system:tenant:update",
        //    "member:tag:create",
        //    "promotion:article:update",
        //    "promotion:diy-template:delete",
        //    "system:error-code:create",
        //    "system:tenant-package:update",
        //    "crm:contact:update",
        //    "promotion:discount-activity:delete",
        //    "infra:codegen:create",
        //    "promotion:coupon-template:create",
        //    "infra:data-source-config:delete",
        //    "product:comment:update",
        //    "promotion:diy-template:use",
        //    "promotion:bargain-record:query",
        //    "infra:api-access-log:query",
        //    "system:mail-log:query",
        //    "mp:auto-reply:create",
        //    "system:sensitive-word:query",
        //    "product:category:create",
        //    "crm:contract:delete",
        //    "system:oauth2-client:create",
        //    "promotion:reward-activity:close",
        //    "bpm:process-instance:cancel",
        //    "bpm:form:export",
        //    "crm:business:update",
        //    "system:sms-channel:create",
        //    "infra:codegen:delete",
        //    "infra:job:query",
        //    "system:sensitive-word:update",
        //    "trade:delivery:pick-up-store:create",
        //    "system:error-code:delete",
        //    "product:category:delete",
        //    "system:oauth2-client:update",
        //    "promotion:diy-page:update",
        //    "pay:order:create",
        //    "system:tenant-package:create",
        //    "promotion:diy-template:create",
        //    "crm:customer:update",
        //    "infra:demo01-contact:create",
        //    "promotion:coupon-template:update",
        //    "system:sms-channel:delete",
        //    "system:tenant-package:query",
        //    "trade:delivery:express-template:query",
        //    "crm:customer-limit-config:export",
        //    "mp:auto-reply:delete",
        //    "mp:account:update",
        //    "system:role:query",
        //    "crm:receivable:export",
        //    "promotion:discount-activity:query",
        //    "system:menu:query",
        //    "crm:receivable-plan:export",
        //    "infra:file-config:query",
        //    "pay:refund:delete",
        //    "bpm:oa-leave:create",
        //    "infra:file-config:create",
        //    "system:mail-template:update",
        //    "promotion:diy-template:update",
        //    "system:user:export",
        //    "bpm:process-instance:create",
        //    "system:dept:query",
        //    "statistics:trade:export",
        //    "promotion:article:delete",
        //    "promotion:seckill-config:update",
        //    "crm:clue:query",
        //    "infra:demo01-contact:query",
        //    "crm:contact:query",
        //    "system:role:delete",
        //    "bpm:task-assign-rule:query",
        //    "system:menu:create",
        //    "system:tenant:query",
        //    "infra:codegen:download",
        //    "trade:delivery:pick-up-store:delete",
        //    "system:dict:query",
        //    "promotion:coupon:query",
        //    "product:spu:delete",
        //    "pay:order:delete",
        //    "system:notice:create",
        //    "product:property:delete",
        //    "system:notify-template:query",
        //    "member:tag:query",
        //    "system:post:update",
        //    "system:oauth2-client:delete",
        //    "system:mail-account:update",
        //    "promotion:article-category:create",
        //    "trade:after-sale:query",
        //    "promotion:bargain-activity:query",
        //    "infra:demo02-category:update",
        //    "pay:merchant:export",
        //    "system:post:export",
        //    "infra:data-source-config:create",
        //    "member:level:create",
        //    "infra:job:trigger",
        //    "system:sms-channel:update",
        //    "trade:brokerage-withdraw:audit",
        //    "system:login-log:query",
        //    "system:role:update",
        //    "system:login-log:export",
        //    "system:notify-template:send-notify",
        //    "promotion:discount-activity:close",
        //    "product:property:update",
        //    "member:user:update-point",
        //    "system:notify-template:delete",
        //    "pay:merchant:query",
        //    "infra:demo01-contact:update",
        //    "system:permission:assign-user-role",
        //    "mp:free-publish:delete",
        //    "infra:demo03-student:create",
        //    "mp:tag:delete",
        //    "infra:job:update",
        //    "crm:contact:export",
        //    "bpm:model:query",
        //    "crm:clue:create",
        //    "promotion:seckill-activity:delete",
        //    "trade:delivery:express:delete",
        //    "crm:receivable:query",
        //    "bpm:user-group:update",
        //    "promotion:combination-record:query",
        //    "pay:merchant:update",
        //    "crm:contract:query",
        //    "bpm:process-instance:query",
        //    "promotion:diy-page:delete",
        //    "system:dict:create",
        //    "mp:free-publish:query",
        //    "system:oauth2-token:delete",
        //    "infra:file:query",
        //    "promotion:article:query",
        //    "mp:account:delete",
        //    "promotion:reward-activity:create",
        //    "point:sign-in-config:update",
        //    "bpm:form:create",
        //    "mp:statistics:query",
        //    "system:post:query",
        //    "promotion:bargain-activity:close",
        //    "point:record:query",
        //    "bpm:task:update",
        //    "pay:app:create",
        //    "system:user:update",
        //    "product:spu:export",
        //    "system:sms-template:query",
        //    "mp:message:send",
        //    "point:config:query",
        //    "infra:codegen:query",
        //    "system:social-client:query",
        //    "promotion:discount-activity:update",
        //    "promotion:combination-activity:delete",
        //    "promotion:bargain-activity:create",
        //    "product:spu:update",
        //    "system:tenant:delete",
        //    "mp:menu:delete",
        //    "mp:user:query",
        //    "member:group:create",
        //    "crm:customer:query",
        //    "point:sign-in-record:delete",
        //    "infra:config:create",
        //    "trade:delivery:express:update",
        //    "system:social-client:create",
        //    "system:mail-template:query",
        //    "crm:business:delete",
        //    "bpm:task-assign-rule:create",
        //    "system:user:query",
        //    "system:error-code:query",
        //    "infra:api-access-log:export",
        //    "trade:config:query",
        //    "infra:data-source-config:update",
        //    "system:social-user:query",
        //    "system:notice:update",
        //    "mp:material:query",
        //    "system:mail-template:create",
        //    "bpm:model:import",
        //    "infra:api-error-log:query",
        //    "crm:contact:delete",
        //    "mp:draft:query",
        //    "crm:customer:delete",
        //    "system:tenant:export",
        //    "promotion:bargain-activity:delete",
        //    "member:user:update",
        //    "member:tag:update",
        //    "mp:message:query",
        //    "infra:file:delete",
        //    "point:sign-in-config:delete",
        //    "system:sms-template:create",
        //    "crm:clue:update",
        //    "promotion:diy-template:query",
        //    "promotion:combination-activity:update",
        //    "mp:user:sync",
        //    "crm:business:create",
        //    "trade:delivery:pick-up-store:export",
        //    "report:go-view-project:delete",
        //    "member:group:update",
        //    "crm:business:query",
        //    "system:user:create",
        //    "system:role:export",
        //    "pay:order:export",
        //    "bpm:model:update",
        //    "infra:file-config:update",
        //    "system:notify-message:query",
        //    "product:spu:query",
        //    "crm:customer:create",
        //    "system:mail-template:delete",
        //    "infra:job:export",
        //    "product:comment:create",
        //    "system:sensitive-word:delete",
        //    "bpm:process-definition:query",
        //    "infra:demo01-contact:export",
        //    "system:sensitive-word:export",
        //    "infra:demo02-category:export",
        //    "trade:brokerage-user:query",
        //    "trade:delivery:express-template:create",
        //    "trade:delivery:express:query",
        //    "bpm:user-group:query",
        //    "system:dept:delete",
        //    "trade:order:pick-up",
        //    "promotion:seckill-config:delete",
        //    "mp:draft:update",
        //    "pay:channel:parsing",
        //    "promotion:banner:query",
        //    "system:mail-template:send-mail",
        //    "system:sms-template:delete",
        //    "system:notify-template:create",
        //    "bpm:task:query",
        //    "mp:tag:create",
        //    "system:notify-template:update",
        //    "pay:refund:query",
        //    "pay:notify:query",
        //    "infra:redis:get-monitor-info",
        //    "mp:tag:update",
        //    "promotion:article-category:query",
        //    "bpm:form:update",
        //    "point:config:save",
        //    "crm:receivable-plan:query",
        //    "bpm:oa-leave:query",
        //    "system:sensitive-word:create",
        //    "member:user:update-balance",
        //    "system:dict:export",
        //    "system:post:create",
        //    "bpm:user-group:create",
        //    "promotion:seckill-config:create",
        //    "infra:redis:get-key-list",
        //    "product:comment:query",
        //    "system:user:delete",
        //    "member:level:query",
        //    "crm:receivable-plan:update",
        //    "system:social-client:delete",
        //    "crm:customer-limit-config:update",
        //    "bpm:model:create",
        //    "crm:business:export",
        //    "infra:data-source-config:query",
        //    "system:permission:assign-role-data-scope",
        //    "promotion:banner:update",
        //    "system:operate-log:query",
        //    "system:sms-log:export",
        //    "crm:customer:export",
        //    "member:group:query",
        //    "promotion:article-category:delete",
        //    "crm:receivable:update",
        //    "system:oauth2-client:query",
        //    "system:operate-log:export",
        //    "mp:auto-reply:query",
        //    "pay:refund:export",
        //    "trade:delivery:express-template:delete",
        //    "crm:contact:create",
        //    "mp:tag:sync",
        //    "system:sms-template:update",
        //    "crm:contract:export",
        //    "promotion:diy-page:create",
        //    "infra:config:export",
        //    "bpm:user-group:delete",
        //    "report:go-view-data:get-by-sql",
        //    "mp:account:query",
        //    "system:tenant-package:delete",
        //    "product:brand:query",
        //    "system:dept:create",
        //    "statistics:trade:query",
        //    "mp:material:upload-permanent",
        //    "bpm:model:delete",
        //    "promotion:coupon-template:delete",
        //    "infra:demo03-student:delete",
        //    "pay:app:query",
        //    "infra:demo01-contact:delete",
        //    "trade:delivery:pick-up-store:query",
        //    "infra:job:delete",
        //    "promotion:diy-page:query",
        //    "trade:delivery:express-template:update",
        //    "product:spu:create",
        //    "promotion:reward-activity:update",
        //    "system:tenant:create",
        //    "trade:brokerage-withdraw:query",
        //    "report:go-view-project:query",
        //    "trade:brokerage-user:clear-bind-user",
        //    "promotion:discount-activity:create",
        //    "mp:free-publish:submit",
        //    "system:error-code:update",
        //    "system:social-client:update",
        //    "trade:brokerage-user:order-query",
        //    "system:sms-channel:query",
        //    "point:sign-in-config:query",
        //    "mp:account:create",
        //    "infra:demo02-category:delete",
        //    "mp:material:delete",
        //    "trade:brokerage-user:update-brokerage-enable",
        //    "mp:tag:query",
        //    "system:notice:delete",
        //    "product:category:update",
        //    "system:post:delete",
        //    "pay:order:update",
        //    "infra:config:update",
        //    "bpm:task-assign-rule:update",
        //    "promotion:coupon:send",
        //    "pay:refund:create",
        //    "crm:clue:export",
        //    "pay:app:delete",
        //    "product:property:query",
        //    "trade:delivery:express-template:export",
        //    "system:error-code:export",
        //    "system:permission:assign-role-menu",
        //    "infra:config:query",
        //    "promotion:reward-activity:query",
        //    "point:sign-in-config:create",
        //    "member:level:delete",
        //    "infra:file-config:delete",
        //    "trade:brokerage-user:user-query",
        //    "infra:codegen:preview",
        //    "promotion:bargain-help:query",
        //    "system:notice:query",
        //    "promotion:coupon-template:query",
        //    "pay:app:update",
        //    "mp:auto-reply:update",
        //    "infra:config:delete",
        //    "system:user:update-password",
        //    "promotion:seckill-activity:query",
        //    "system:oauth2-token:page",
        //    "system:mail-account:query",
        //    "member:user:update-level",
        //    "promotion:article-category:update",
        //    "promotion:combination-activity:create",
        //    "system:sms-template:export",
        //    "pay:merchant:create",
        //    "infra:build:list",
        //    "infra:codegen:update",
        //    "infra:data-source-config:export",
        //    "system:user:import",
        //    "infra:swagger:list",
        //    "crm:contract:update",
        //    "promotion:article:create",
        //    "crm:customer-limit-config:delete",
        //    "promotion:seckill-activity:create",
        //    "system:menu:delete",
        //    "trade:delivery:express:create",
        //    "promotion:coupon:delete",
        //    "promotion:seckill-activity:close",
        //    "promotion:reward-activity:delete",
        //    "point:sign-in-record:query",
        //    "member:user:query",
        //    "mp:menu:query",
        //    "infra:demo03-student:update",
        //    "system:user:list",
        //    "product:property:create",
        //    "promotion:seckill-config:query",
        //    "mp:menu:save",
        //    "report:go-view-project:create",
        //    "mp:account:qr-code",
        //    "mp:account:clear-quota",
        //    "mp:user:update",
        //    "system:role:create",
        //    "bpm:form:delete",
        //    "infra:demo03-student:query",
        //    "system:dict:delete",
        //    "product:brand:update",
        //    "infra:demo03-student:export",
        //    "trade:brokerage-record:query",
        //    "cms:article:add",
        //    "crm:business-status:create",
        //    "crm:business-status:update",
        //    "crm:business-status:delete",
        //    "cms:article:update",
        //    "promotion:group-buying:query",
        //    "promotion:group-buying:update",
        //    "promotion:group-buying:close",
        //    "promotion:group-buying:delete"};
        [HttpGet]
        [ActionName("get-permission-info")]
        public async Task<Result<UserInfoModel>> GetPermissionInfo()
        {
            // 1.1 获得用户信息
            var user = await _userAppService.GetAsync(CurrentUser.Id.Value);

            if (user == null)
            {
                return Result<UserInfoModel>.Error(L[""]);
            }
            // 1.2 获得角色列表
            UserInfoModel model = new UserInfoModel();
            model.Roles = CurrentUser.Roles;
            model.Permissions = await _rolePermissionAppService.GetGrantedPermissionsAsync();
            //model.Permissions = permess.ToList();
            // 1.3 获得菜单列表
            var roles = await _userAppService.GetRoleByUserIdAsync(CurrentUser.Id.Value);
            var menuIds = await _roleMenuAppService.GetListByRoleIds(roles.Select(c => c.Id).ToList());
            List<MenusDto> menuList;
   
            menuList = await _menusAppService.GetListAsync(menuIds.Select(c => c.MenuId).ToList(), null, MenuScopeTypes.Manage);

            var parent = menuList.Where(c => c.ParentId == null&&(c.MenuType == (int)MenuTypes.Memu|| c.MenuType == (int)MenuTypes.Dir)).ToList();
            List< RouteRaw > list = new List< RouteRaw >();
            foreach (var menu in parent) {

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
                if(tree != null&&tree.Children!=null &&tree.Children.Count>0)
                {
                    m.Children = new List<RouteRaw>();
                    m.Children.AddRange(tree.Children);
                }
                list.Add(m);
            }

            model.Menus = list;

            model.User = new UserModel {
                Id = user.Id,
                Nickname = user.Name
            };
            // 2. 拼接结果返回
            return Result<UserInfoModel>.Success(model);
        }

        private RouteRaw RecursionMenu(List<MenusDto> infoDtos,
            Guid parentId)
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
                if (rem != null && rem.Count>0) {
                    child.Children = new List<RouteRaw>();
                    child.Children.AddRange(RecursionMenu(infoDtos, item.Id).Children);
                }
                
                 tree.Children .Add(child);
            }

            return tree;
        }
        //[HttpPost]
        //[Route("checkPassword")]
        //[ApiExplorerSettings(IgnoreApi = true)]
        //public virtual Task<AbpLoginResult> CheckPasswordCompatible(UserLoginInfo login)
        //{
        //    return CheckPassword(login);
        //}

        //[HttpPost]
        //[Route("check-password")]
        //public virtual async Task<AbpLoginResult> CheckPassword(UserLoginInfo login)
        //{
        //    ValidateLoginInfo(login);

        //    await ReplaceEmailToUsernameOfInputIfNeeds(login);

        //    var identityUser = await UserManager.FindByNameAsync(login.UserNameOrEmailAddress);

        //    if (identityUser == null)
        //    {
        //        return new AbpLoginResult(LoginResultType.InvalidUserNameOrPassword);
        //    }

        //    await IdentityOptions.SetAsync();
        //    return GetAbpLoginResult(await SignInManager.CheckPasswordSignInAsync(identityUser, login.Password, true));
        //}
        #endregion
    }
}
