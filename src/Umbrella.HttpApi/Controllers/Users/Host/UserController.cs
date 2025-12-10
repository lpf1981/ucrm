using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Models.Users.Host;
using Umbrella.Systems;
using Umbrella.Users;
using Volo.Abp.Account;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Controllers.Users.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/users/[controller]/[action]")]
    public class UserController : UmbrellaController
    {
        #region Fileds
        protected IUserAppService _userAppService;
        private readonly IUserInformationAppService _userInformationAppService;
        private readonly IOrganizationUnitAppService _organizationUnitAppService;
        private readonly IVoloTenantAppService _tenantAppService;
        private readonly IDataFilter _dataFilter;
        #endregion

        #region Constructor
        public UserController(
             IUserAppService userAppService,
             IUserInformationAppService userInformationAppService,
             IOrganizationUnitAppService organizationUnitAppService,
             IVoloTenantAppService tenantAppService,
             IDataFilter dataFilter)
        {
            LocalizationResource = typeof(AccountResource);

            _userAppService = userAppService;
            _userInformationAppService = userInformationAppService;
            _organizationUnitAppService = organizationUnitAppService;
            _tenantAppService = tenantAppService;
            _dataFilter = dataFilter;
        }
        #endregion

        #region Methods

        #region 分页查询用户

        /// <summary>
        /// 分页查询用户
        /// </summary>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<HostUserModel>>> GetPagedListAsync(PagedUserDto input)
        {
            using (_dataFilter.Disable<IMultiTenant>())
            {
                var users = await _userAppService.GetPagedListAsync(input);

                List<HostUserModel> list = new List<HostUserModel>();
                var userIds = users.Items.Select(c => c.Id).ToList();
                var tenantIds = users.Items.Where(c => c.TenantId.HasValue).Select(c => c.TenantId.Value).ToList();

                var info = await _userInformationAppService.GetListAsync(userIds);
                var tenant = await _tenantAppService.GetListAsync(tenantIds);
                var dep = await _organizationUnitAppService.GetListByUserAsync(userIds);
                foreach (var user in users.Items)
                {
                    var model = new HostUserModel
                    {
                        CreationTime = user.CreationTime,
                        deptName = string.Empty,
                        Id = user.Id,
                        Mobile = user.PhoneNumber,
                        NickName = string.Empty,
                        Status = 0,
                        UserName = user.UserName
                    };
                    if (dep.TryGetValue(user.Id, out var deptList) && deptList.Any())
                    {
                        model.deptName = deptList.First();
                    }
                    var userInfo = info.FirstOrDefault(x => x.UserId == user.Id);
                    var tenantInfo = tenant.FirstOrDefault(c => c.Id == user.TenantId);
                    if (userInfo != null)
                    {
                        model.NickName = userInfo.Nickname;
                        model.Mobile = userInfo.Mobile;
                    }

                    if (tenantInfo != null)
                    {
                        model.TenantName = tenantInfo.Name;
                    }

                    list.Add(model);
                }
                var result = new PagedResultDto<HostUserModel>(users.TotalCount, list);
                return Result<PagedResultDto<HostUserModel>>.Success(result);
            }
        }
        #endregion

        #region 获取用户精简信息列表

        /// <summary>
        /// 获取用户精简信息列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-simple-list")]
        public async Task<Result<List<UserSimpleDto>>> GetSimpleUserList()
        {
            var list = await _userAppService.GetListAsync();
            return Result<List<UserSimpleDto>>.Success(list);
        }
        #endregion

        #region 用户导出列表
        /// <summary>
        /// 用户导出列表
        /// </summary>
        [HttpGet]
        [ActionName("export-async")]
        public async Task<Result<ActionResult>> ExportAsync(PagedUserDto input)
        {
            var result = await _userAppService.ExportAsync(input);
            var file = File(result, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "data.xlsx");

            return Result<ActionResult>.Success(file);
        }
        #endregion

        #region 新增用户
        /// <summary>
        /// 新增用户
        /// </summary>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<IdentityUserDto>> CreateAsync(IdentityUserCreateDto input)
        {
            var result = await _userAppService.CreateAsync(input);
            return Result<IdentityUserDto>.Success(result);
        }
        #endregion

        #region 更新用户
        /// <summary>
        /// 更新用户
        /// </summary>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<IdentityUserDto>> UpdateAsync(IdentityUserDto input)
        {
            var result = await _userAppService.UpdateAsync(input);
            return Result<IdentityUserDto>.Success(result);
        }
        #endregion

        #region 删除用户
        /// <summary>
        /// 删除用户
        /// </summary>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync(Guid id)
        {
            var result = await _userAppService.DeleteAsync(id);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 获取用户详情
        /// <summary>
        /// 获取用户详情
        /// </summary>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<IdentityUserDto>> GetAsync([FromQuery] Guid id)
        {
            var result = await _userAppService.GetAsync(id);

            return Result<IdentityUserDto>.Success(result);
        }
        #endregion

        #region 获取用户角色信息
        /// <summary>
        /// 获取用户角色信息
        /// </summary>
        [HttpGet]
        [ActionName("get-role-byUserId")]
        public async Task<Result<List<IdentityRoleDto>>> GetRoleByUserIdAsync(Guid id)
        {
            var result = await _userAppService.GetRoleByUserIdAsync(id);
            return Result<List<IdentityRoleDto>>.Success(result);
        }
        #endregion

        #region 修改密码
        /// <summary>
        /// 修改密码
        /// </summary>
        [HttpPut]
        [ActionName("change-password")]
        public async Task<Result<bool>> ChangePasswordAsync(ChangePasswordInput input)
        {
            var result = await _userAppService.ChangePasswordAsync(input);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 锁定用户
        /// <summary>
        /// 锁定用户
        /// </summary>
        [HttpPut]
        [ActionName("lock-async")]
        public async Task<Result<bool>> LockAsync(LockUserDto input)
        {
            var result = await _userAppService.LockAsync(input);

            return Result<bool>.Success(result);
        }
        #endregion

        #endregion
    }
}
