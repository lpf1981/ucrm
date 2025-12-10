using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Permissions;
using Volo.Abp;
using Volo.Abp.Account;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Identity;
using Volo.Abp.Users;
using System.Reflection;
using Umbrella.Directories;
using System.Linq;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Authorization.Permissions;
using System.Collections.Specialized;
using Umbrella.Systems;
using Volo.Abp.TenantManagement;

namespace Umbrella.Users
{
    [RemoteService(IsEnabled = false)]
    public class UserAppService : ApplicationService, IUserAppService
    {
        #region Fields
        private readonly IIdentityUserAppService _identityUserAppService;
        private readonly IdentityUserManager _userManager;
        private readonly IIdentityUserRepository _identityUserRepository;
        private readonly IRepository<Volo.Abp.Identity.IdentityUser, Guid> _userRepository;
        private readonly IPermissionChecker _permissionChecker;
        private readonly IPermissionDefinitionManager _permissionDefinitionManager;
        private readonly ICurrentUser _currentUser;
        private readonly IOptions<IdentityOptions> _options;

        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public UserAppService(
            IIdentityUserAppService identityUserAppService,
            IdentityUserManager userManager,
            IIdentityUserRepository identityUserRepository,
            IRepository<Volo.Abp.Identity.IdentityUser, Guid> userRepository,
            IOptions<IdentityOptions> options,
            IPermissionChecker permissionChecker,
            IPermissionDefinitionManager permissionDefinitionManager,
            ICurrentUser currentUser)
        {
            _identityUserAppService = identityUserAppService;
            _userManager = userManager;
            _identityUserRepository = identityUserRepository;
            _userRepository = userRepository;
            _permissionChecker = permissionChecker;
            _permissionDefinitionManager = permissionDefinitionManager;
            _options = options;
            _currentUser = currentUser;
        }

        #endregion

        #region Methods

        #region 分页查询用户

        /// <summary>
        /// 分页查询用户
        /// </summary>
        public virtual async Task<PagedResultDto<IdentityUserDto>> GetPagedListAsync(PagedUserDto input)
        {
            var request = new GetIdentityUsersInput
            {
                Filter = input.Filter?.Trim(),
                MaxResultCount = input.MaxResultCount,
                SkipCount = input.SkipCount,
                Sorting = " LastModificationTime desc"
            };

            var count = await _identityUserRepository.GetCountAsync(request.Filter);
            var source = await _identityUserRepository
                .GetListAsync(request.Sorting, request.MaxResultCount, request.SkipCount, request.Filter);


            //var list = new List<MyAbpUsers>();
            //foreach (var m in source)
            //{
            //    var myuser = ObjectMapper.Map<Volo.Abp.Identity.IdentityUser, MyAbpUsers>(m);
            //    myuser.ShippingAddressId = m.GetProperty<Guid>("ShippingAddressId");
            //    list.Add(myuser);

            //}
            return new PagedResultDto<IdentityUserDto>(count, ObjectMapper.Map<List<Volo.Abp.Identity.IdentityUser>, List<IdentityUserDto>>(source));
        }
        #endregion

        #region 用户导出列表

        /// <summary>
        /// 用户导出列表
        /// </summary>
        [Authorize(UmbrellaPermissions.SystemManagement.UserManagement.UserExport)]
        public virtual async Task<byte[]> ExportAsync(PagedUserDto input)
        {
            var request = new GetIdentityUsersInput
            {
                Filter = input.Filter?.Trim(),
                MaxResultCount = input.MaxResultCount,
                SkipCount = input.SkipCount,
                Sorting = " LastModificationTime desc"
            };
            var source = await _identityUserRepository
                .GetListAsync(request.Sorting, request.MaxResultCount, request.SkipCount, request.Filter);
            var result = ObjectMapper.Map<List<Volo.Abp.Identity.IdentityUser>, List<ExportIdentityUserDto>>(source);

            byte[] excelData = ExportToExcel(result);

            return excelData;

        }
        #endregion

        #region 新增用户

        /// <summary>
        /// 新增用户
        /// </summary>
        [Authorize(IdentityPermissions.Users.Create)]
        public virtual async Task<IdentityUserDto> CreateAsync(IdentityUserCreateDto input)
        {
            // abp 5.0 之后新增字段,是否运行用户登录，默认设置为true
            input.IsActive = true;
            //var user = ObjectMapper.Map<IdentityUserCreateDto, Volo.Abp.Identity.IdentityUser>(input);
            //user.NormalizedEmail() =  string.IsNullOrEmpty(user.Email)? "TEST@KING.COM":user.Email.ToUpper();
            //user.EmailAddress = user.EmailAddress ?? "test@king.com";
            var result = await _identityUserAppService.CreateAsync(input);
            return result;
            //return ObjectMapper.Map<Volo.Abp.Identity.IdentityUser, IdentityUserDto>(result);
            //var model = ObjectMapper.Map<IdentityUserDto, MyAbpUsers>(result);
            //return model;
        }
        #endregion

        #region 更新用户

        /// <summary>
        /// 更新用户
        /// </summary>
        [Authorize(IdentityPermissions.Users.Update)]
        public virtual async Task<IdentityUserDto> UpdateAsync(IdentityUserDto input)
        {
            input.IsActive = true;

            var entity = ObjectMapper.Map<IdentityUserDto, Volo.Abp.Identity.IdentityUser>(input);
            //entity.SetProperty("DefaultCurrencyId", input.DefaultCurrencyId);
            //entity.SetProperty("NickName", input.NickName);
            //entity.SetProperty("ParentId", input.ParentId);
            //entity.SetProperty("ShippingAddressId", input.ShippingAddressId);

            var result = await _identityUserRepository.UpdateAsync(entity);
            return ObjectMapper.Map<Volo.Abp.Identity.IdentityUser, IdentityUserDto>(result);
        }
        #endregion

        #region 删除用户

        /// <summary>
        /// 删除用户
        /// </summary>
        [Authorize(IdentityPermissions.Users.Delete)]
        public virtual async Task<bool> DeleteAsync(Guid input)
        {
            try
            {
                await _identityUserRepository.DeleteAsync(input);
                return true;
            }
            catch (Exception ex) {

                return false;
            }
            
        }
        #endregion

        #region 获取用户角色信息
        /// <summary>
        /// 获取用户角色信息
        /// </summary>
        public virtual async Task<List<IdentityRoleDto>> GetRoleByUserIdAsync(Guid input)
        {
            var roles = await _identityUserRepository.GetRolesAsync(input);
            return ObjectMapper.Map<List<Volo.Abp.Identity.IdentityRole>, List<IdentityRoleDto>>(roles);
        }
        #endregion

        #region 修改密码

        /// <summary>
        /// 修改密码
        /// </summary>
        public virtual async Task<bool> ChangePasswordAsync(ChangePasswordInput input)
        {
            await _options.SetAsync();
            var identityUser = await _userManager.GetByIdAsync(base.CurrentUser.GetId());
            IdentityResult result;
            if (identityUser.PasswordHash == null)
            {
                result = await _userManager.AddPasswordAsync(identityUser, input.NewPassword);
                result.CheckErrors();
            }
            else
            {
                result = await _userManager.ChangePasswordAsync(identityUser, input.CurrentPassword, input.NewPassword);
                result.CheckErrors();
            }

            return result.Succeeded;
        }
        #endregion

        #region 锁定用户

        /// <summary>
        /// 锁定用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(UmbrellaPermissions.SystemManagement.UserManagement.UserEnable)]
        public virtual async Task<bool> LockAsync(LockUserDto input)
        {
            var identityUser = await _userManager.GetByIdAsync(input.UserId);
            if (identityUser == null || identityUser.Id == Guid.Empty) {
                return false;
            }
            identityUser.SetIsActive(input.Locked);
            var result = await _userManager.UpdateAsync(identityUser);

            return result.Succeeded;
        }
        #endregion

        #region 获取用户信息

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<IdentityUserDto> GetAsync(Guid input)
        {
            var identityUser = await _userManager.GetByIdAsync(input);
            var result = ObjectMapper.Map<Volo.Abp.Identity.IdentityUser, IdentityUserDto>(identityUser);

            return result;
        }
        #endregion

        #region 获取用户

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="mobile">电话</param>
        /// <returns></returns>
        public async Task<IdentityUserDto> GetByMobileAsync(string mobile)
        {
            var identityUser = await _userRepository.FirstOrDefaultAsync(c => c.PhoneNumber == mobile);
            var result = ObjectMapper.Map<Volo.Abp.Identity.IdentityUser, IdentityUserDto>(identityUser);

            return result;
        }
        #endregion

        #region 根据ID列表获取用户信息

        /// <summary>
        /// 根据ID列表获取用户信息
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<IdentityUserDto>> GetListAsync(List<Guid> ids)
        {
            var identityUsers = await _identityUserRepository.GetListByIdsAsync(ids);
            return ObjectMapper.Map<List<Volo.Abp.Identity.IdentityUser>, List<IdentityUserDto>>(identityUsers); ;
        }
        #endregion

        #region 根据昵称获取用户列表

        /// <summary>
        /// 根据昵称获取用户列表
        /// </summary>
        /// <param name="nickName"></param>
        /// <returns></returns>
        public async Task<List<IdentityUserDto>> GetUserListByNickname(string nickName)
        {
            var user = await _identityUserRepository.GetListAsync(name: nickName);

            return ObjectMapper.Map<List<Volo.Abp.Identity.IdentityUser>, List<IdentityUserDto>>(user);
        }
        #endregion

        #region 是否是管理员

        /// <summary>
        /// 是否是管理员
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="roleName"></param>
        /// <param name="onlyActiveCustomerRoles"></param>
        /// <returns></returns>
        public async Task<bool> IsAdminAsync(Guid userId, string roleName, bool onlyActiveCustomerRoles)
        {
            return await IsInCustomerRoleAsync(userId, roleName, onlyActiveCustomerRoles);
        }
        #endregion

        #region 判断用户是否在指定的组内

        /// <summary>
        /// 判断用户是否在指定的组内
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="normalizedName"></param>
        /// <param name="onlyActiveCustomerRoles"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<bool> IsInCustomerRoleAsync(Guid userId, string normalizedName, bool onlyActiveCustomerRoles = true)
        {
            if (userId == Guid.Empty)
                throw new ArgumentNullException("");

            if (string.IsNullOrEmpty(normalizedName))
                throw new ArgumentNullException("");

            var customerRoles = await GetCustomerRolesAsync(userId, !onlyActiveCustomerRoles);

            return customerRoles?.Any(cr => cr.Name == normalizedName) ?? false;
        }
        #endregion

        #region 获取用户的收件地址

        /// <summary>
        /// 获取用户的收件地址
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task<AddressInfoDto> GetCustomerShippingAddressAsync(IdentityUserDto user)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region 获取用户组

        /// <summary>
        /// 获取用户组
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="showHidden"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="NotImplementedException"></exception>

        public async Task<List<IdentityRoleDto>> GetCustomerRolesAsync(Guid userId, bool showHidden = false)
        {
            if (userId == Guid.Empty)
                throw new ArgumentNullException("");
            //string cacheKey = "";
            ////准备数据
            //var result = await _distributedCache.GetOrAddAsync(
            //    cacheKey,
            //    async () => await _customerRoleRepository(query =>
            //    {
            //        return from cr in query
            //               join crm in _customerCustomerRoleMappingRepository.Table on cr.Id equals crm.CustomerRoleId
            //               where crm.CustomerId == customer.Id &&
            //                     (showHidden || cr.Active)
            //               select cr;
            //    }),
            //    () => new Microsoft.Extensions.Caching.Distributed.DistributedCacheEntryOptions
            //    {
            //        AbsoluteExpiration = DateTimeOffset.Now.AddHours(2)
            //    });
            //return result as PagedResultDto<RecurringPaymentDto>;

            throw new NotImplementedException();

        }
        #endregion

        #region 移除用户组关联
        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="role"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task RemoveCustomerRoleMappingAsync(Guid userId, Guid role)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region 添加用户组关联

        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleMapping"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task AddCustomerRoleMappingAsync(IdentityRoleDto roleMapping)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region 获取组信息

        /// <summary>
        /// 获取组信息
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task<ListResultDto<IdentityRoleDto>> GetRolesAsync()
        {
            throw new NotImplementedException();
        }
        #endregion

        #region 判断是否注册

        /// <summary>
        /// 判断是否注册
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="onlyPhoneNumber"></param>
        /// <param name="onlyEmailAddress"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task<bool> IsRegisteredAsync(IdentityUserDto customer, bool onlyPhoneNumber = false, bool onlyEmailAddress = false)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region 检测数据

        /// <summary>
        /// 检测数据
        /// </summary>
        /// <param name="customer"></param>
        /// <param name="storeId"></param>
        /// <param name="clearCouponCodes"></param>
        /// <param name="clearCheckoutAttributes"></param>
        /// <param name="clearRewardPoints"></param>
        /// <param name="clearShippingMethod"></param>
        /// <param name="clearPaymentMethod"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task ResetCheckoutDataAsync(IdentityUserDto customer, Guid storeId, bool clearCouponCodes = false, bool clearCheckoutAttributes = false, bool clearRewardPoints = true, bool clearShippingMethod = true, bool clearPaymentMethod = true)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region 是否是游客

        /// <summary>
        /// 是否是游客
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="onlyActiveCustomerRoles"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task<bool> IsGuestAsync(Guid userId, bool onlyActiveCustomerRoles = true)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region 获取用户列表
        public async Task<List<UserSimpleDto>> GetListAsync()
        {
            var list = await _identityUserRepository.GetListAsync("", 1000, 0, "", false, null, null);
            List<UserSimpleDto> users = new List<UserSimpleDto>();
            foreach (var m in list)
            {
                UserSimpleDto user = new UserSimpleDto
                {

                    Id = m.Id,
                    Username = m.Name,
                    Nickname = m.Name
                };
                users.Add(user);
            }
            return users;
        }
        #endregion

        #region 获取用户权限列表

        public async Task<List<string>> GetCurrentUserPermissionsAsync()
        {
            var permissions = new List<string>();

            if (!_currentUser.IsAuthenticated)
            {
                return permissions;
            }

            // 获取所有已定义的权限
            var allPermissions = await _permissionDefinitionManager.GetPermissionsAsync();

            foreach (var permission in allPermissions)
            {
                if (await _permissionChecker.IsGrantedAsync(permission.Name))
                {
                    permissions.Add(permission.Name);
                }
            }

            return permissions;
        }
        #endregion

        #region 校验用户们是否有效
        /// <summary>
        /// 校验用户们是否有效。如下情况，视为无效：
        /// 1. 用户编号不存在
        /// 2. 用户被禁用
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task ValidateUserListAsync(List<Guid> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return;
            }
            // 获得岗位信息
            var users = (await GetListAsync(ids)).ToDictionary(c => c.Id);

            //校验
            foreach (var id in ids)
            {
                if (!users.TryGetValue(id, out IdentityUserDto user))
                {
                    throw new Exception(L["USER_NOT_EXISTS"]);
                }

                if (user.LockoutEnabled == true)
                {
                    throw new Exception(string.Format(L["DEPT_NOT_ENABLE"], user.Name));
                }
            }
        }
        #endregion

        #region
        public async Task<IdentityUserDto> FindByNameAsync(string name) {

            var identityUser = await _userManager.FindByNameAsync(name);

            var result = ObjectMapper.Map<Volo.Abp.Identity.IdentityUser, IdentityUserDto>(identityUser);

            return result;
        }
        #endregion
        public async Task ResetTenantAdminPassword(Guid tenantId)
        {
            using (CurrentTenant.Change(tenantId)) // 切换到你的租户
            {
                var admin = await _userRepository.FirstAsync(x => x.UserName == "admin");

                // 删除原密码
                await _userManager.RemovePasswordAsync(admin);

                // 添加新密码
                await _userManager.AddPasswordAsync(admin, "1q2w3e4r!");

                // 保存
                await _userRepository.UpdateAsync(admin, true);
            }
        }
        #endregion

        #region Utility
        private byte[] ExportToExcel<T>(List<T> data)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (ExcelPackage package = new ExcelPackage())
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Sheet1");

                // 写入表头
                PropertyInfo[] properties = typeof(T).GetProperties();
                for (int i = 0; i < properties.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = properties[i].Name;
                }

                // 写入数据
                for (int i = 0; i < data.Count; i++)
                {
                    for (int j = 0; j < properties.Length; j++)
                    {
                        worksheet.Cells[i + 2, j + 1].Value = properties[j].GetValue(data[i]);
                    }
                }
                return package.GetAsByteArray();
            }
        }
        #endregion

    }
}
