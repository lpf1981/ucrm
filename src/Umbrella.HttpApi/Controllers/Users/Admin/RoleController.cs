using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Models.Users;
using Umbrella.Systems;
using Umbrella.Users;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace Umbrella.Controllers.Users.Admin
{
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/users/[controller]/[action]")]
    [Authorize]
    public class RoleController : UmbrellaController
    {
        #region Fileds
        protected IRoleAppService _roleAppService;
        private readonly ICurrentUser _currentUser;
        #endregion

        #region Constructor
        public RoleController(
             IRoleAppService roleAppService,
             ICurrentUser currentUser)
        {
            LocalizationResource = typeof(AccountResource);

            _roleAppService = roleAppService;
            _currentUser = currentUser;
        }
        #endregion

        #region Methods

        #region 获取全部的组

        [HttpGet]
        [ActionName("get-list-async")]
        public async Task<Result<ListResultDto<AbpRoleDto>>> AllListAsync()
        {
            var result = await _roleAppService.AllListAsync();
            return Result<ListResultDto<AbpRoleDto>>.Success(result);
        }
        #endregion

        #region  分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<AbpRoleDto>>> GetPagedListAsync([FromQuery] PagedRoleDto input)
        {
            var result = await _roleAppService.GetPagedListAsync(input);
            return Result<PagedResultDto<AbpRoleDto>>.Success(result);
        }
        #endregion

        #region 新建数据

        /// <summary>
        /// 新建数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<IdentityRoleDto>> CreateAsync([FromBody] IdentityRoleCreateDto input)
        {
            var result = await _roleAppService.CreateAsync(input);
            return Result<IdentityRoleDto>.Success(result);
        }
        #endregion

        #region 修改数据

        /// <summary>
        /// 修改数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<IdentityRoleDto>> UpdateAsync([FromBody] UpdateRoleModel input)
        {
            IdentityRoleUpdateDto roleDto = new IdentityRoleUpdateDto
            {
                Name = input.Name,
                IsPublic = input.IsPublic==1,
            };
            roleDto.SetProperty("Code",input.Code);
            roleDto.SetProperty("Remark", input.Description);

            var result = await _roleAppService.UpdateAsync(input.Id, roleDto);
            return Result<IdentityRoleDto>.Success(result);
        }
        #endregion

        #region 删除数据

        /// <summary> 
        /// 删除数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromBody] Guid input)
        {
            await _roleAppService.DeleteAsync(input);
            return Result<bool>.Success(true);
        }
        #endregion

        #region  获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<AbpRoleDto>> GetAsync([FromQuery] Guid id)
        {
            var result = await _roleAppService.GetAsync(id);
            return Result<AbpRoleDto>.Success(result);
        }
        #endregion

        #region  查询角色（精简)列表

        /// <summary>
        /// 查询角色（精简)列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-simple-list")]
        public async Task<Result<PagedResultDto<AbpRoleDto>>> GetSimpleListAsync([FromQuery] PagedRoleDto input)
        {
            var result = await _roleAppService.GetPagedListAsync(input);
            return Result<PagedResultDto<AbpRoleDto>>.Success(result);
        }
        #endregion

        #endregion
    }
}
