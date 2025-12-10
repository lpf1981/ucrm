using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Users;
using Volo.Abp.Account.Localization;
using Volo.Abp.Account;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;
using Volo.Abp.Identity;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Microsoft.AspNetCore.Identity;

namespace Umbrella.Controllers.Users.Admin
{
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/users/[controller]/[action]")]
    [Authorize]
    public class UserController : UmbrellaController
    {
        #region Fileds
        protected IUserAppService _userAppService;
        protected readonly IIdentityUserAppService _identityUserAppService;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IDataFilter _dataFilter;
        #endregion

        #region Constructor
        public UserController(
             IUserAppService userAppService,
             IIdentityUserAppService identityUserAppService,
             IDataFilter dataFilter)
        {
            LocalizationResource = typeof(AccountResource);

            _userAppService = userAppService;
            _identityUserAppService = identityUserAppService;
            _dataFilter = dataFilter;
        }
        #endregion

        #region Methods

        /// <summary>
        /// 分页查询用户
        /// </summary>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<IdentityUserDto>>> GetPagedListAsync([FromQuery]PagedUserDto input)
        {
            var result = await _userAppService.GetPagedListAsync(input);

            return Result<PagedResultDto<IdentityUserDto>>.Success(result);
        }

        /// <summary>
        /// 用户导出列表
        /// </summary>
        [HttpGet]
        [ActionName("export-async")]
        public async Task<Result<ActionResult>> ExportAsync([FromQuery]PagedUserDto input)
        {
            var result = await _userAppService.ExportAsync(input);
            var file = File(result, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "data.xlsx");

            return Result<ActionResult>.Success(file);
        }

        /// <summary>
        /// 新增用户
        /// </summary>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<IdentityUserDto>> CreateAsync([FromBody]IdentityUserCreateDto input)
        {
            try
            {
                var user = new IdentityUserCreateDto { 
                    UserName =input.UserName,
                    Email = input.Email,
                    Password = input.Password, 
                    Name= input.UserName,
                };
                var result = await _identityUserAppService.CreateAsync(user);
                if (result!=null)
                {
                    //添加用户到指定的组
                    //var addToRoleResult = await _userManager.AddToRoleAsync(user, "Admin");
                    var map = ObjectMapper.Map<IdentityUserCreateDto, IdentityUserDto>(user);
                    return Result<IdentityUserDto>.Success(map);
                }
                return Result<IdentityUserDto>.Error(L[""]);
            }
            catch(Exception ex)
            {
                return Result<IdentityUserDto>.Error(ex.Message);
            }

        }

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

        /// <summary>
        /// 删除用户
        /// </summary>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync(Guid input)
        {
           var result =  await _userAppService.DeleteAsync(input);
            return Result<bool>.Success(result);
        }

        /// <summary>
        /// 获取用户角色信息
        /// </summary>
        [HttpGet]
        [ActionName("get-role-by-userId")]
        public async Task<Result<List<IdentityRoleDto>>> GetRoleByUserIdAsync(Guid input)
        {
            var result = await _userAppService.GetRoleByUserIdAsync(input);
            return Result<List<IdentityRoleDto>>.Success(result);
        }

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

        [HttpGet]
        [ActionName("get-simple-list")]
        public async Task<Result<List<UserSimpleDto>>> GetListAsync() {

            var result = await _userAppService.GetListAsync();
            return Result<List<UserSimpleDto>>.Success(result);
        }
        #endregion
    }
}
