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
using Volo.Abp.MultiTenancy;

namespace Umbrella.Controllers.Users.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/users/[controller]/[action]")]
    public class RoleController : UmbrellaController
    {
        #region Fileds
        protected IRoleAppService _roleAppService;
        private readonly IDataFilter _dataFilter;
        #endregion

        #region Constructor
        public RoleController(
             IRoleAppService roleAppService,
             IDataFilter dataFilter)
        {
            LocalizationResource = typeof(AccountResource);

            _roleAppService = roleAppService;
            _dataFilter = dataFilter;
        }
        #endregion

        #region Methods

        #region 获取全部的组

        [HttpGet]
        [ActionName("get-all-list")]
        public async Task<Result<ListResultDto<AbpRoleDto>>> AllListAsync()
        {
            using (_dataFilter.Disable<IMultiTenant>())
            {
                var list = await _roleAppService.AllListAsync();
                return Result<ListResultDto<AbpRoleDto>>.Success(list);
            }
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
            var list = await _roleAppService.GetPagedListAsync(input);
            return Result<PagedResultDto<AbpRoleDto>>.Success(list);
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
        public async Task<Result<IdentityRoleDto>> CreateAsync([FromBody] CreateRoleDto input)
        {
            var entity = ObjectMapper.Map<CreateRoleDto, IdentityRoleCreateDto>(input);
            entity.SetProperty("Code", input.Code);
            entity.SetProperty("SortIndex", input.SortIndex);
            entity.SetProperty("Remark", input.Description);
            var result = await _roleAppService.CreateAsync(entity);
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
                IsPublic = input.IsPublic == 1,
            };
            roleDto.SetProperty("Code", input.Code);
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
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            var result = await _roleAppService.DeleteAsync(id);

            return Result<bool>.Success(result);
        }
        #endregion

        #region 删除数据

        /// <summary> 
        /// 删除数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("delete-list")]
        public async Task<Result<bool>> BatchDeleteAsync([FromQuery] List<Guid> ids)
        {
            var result = await _roleAppService.DeleteAsync(ids);

            return Result<bool>.Success(result);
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
