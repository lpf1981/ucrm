using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Users;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Data;
using Volo.Abp.Identity;

namespace Umbrella.Systems
{
    //[Authorize(Policy = IdentityPermissions.Roles.Default)]
    [RemoteService(IsEnabled = false)]
    public class RoleAppService : ApplicationService, IRoleAppService
    {
        #region Fileds
        private readonly IIdentityRoleAppService _identityRoleAppService;
        private readonly IRoleRepository _roleRepository;
        private readonly IRoleMenuRepository _roleMenuRepository;
        private readonly IIdentityRoleRepository _identityRoleRepository;

        #endregion

        #region Constructor

        public RoleAppService(
            IIdentityRoleAppService identityRoleAppService,
            IRoleRepository roleRepository,
            IRoleMenuRepository roleMenuRepository)
        {
            _identityRoleAppService = identityRoleAppService;

            _roleRepository = roleRepository;
            _roleMenuRepository = roleMenuRepository;
        }
        #endregion

        #region Methods

        #region 获取所有角色

        /// <summary>
        /// 获取所有角色
        /// </summary>
        public virtual async Task<ListResultDto<AbpRoleDto>> AllListAsync()
        {
            List<IdentityRole> source =
                await _roleRepository.GetListAsync(false)
                    .ConfigureAwait(continueOnCapturedContext: false);
            return new ListResultDto<AbpRoleDto>(
                ObjectMapper.Map<List<IdentityRole>, List<AbpRoleDto>>(source));
        }
        #endregion

        #region 分页查询角色

        /// <summary>
        /// 分页查询角色
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public virtual async Task<PagedResultDto<AbpRoleDto>> GetPagedListAsync(PagedRoleDto input)
        {
            var list = await _roleRepository
                .GetPagedListAsync(input.Filter, input.SkipCount, input.MaxResultCount, null, false, default)
                .ConfigureAwait(continueOnCapturedContext: false);
            return new PagedResultDto<AbpRoleDto>(
                list.TotalCount,
                ObjectMapper.Map<List<IdentityRole>, List<AbpRoleDto>>(list.Items));
        }
        #endregion

        #region 创建角色

        /// <summary>
        /// 创建角色
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(IdentityPermissions.Roles.Create)]
        public virtual async Task<IdentityRoleDto> CreateAsync(IdentityRoleCreateDto input)
        {
            return await _identityRoleAppService.CreateAsync(input);
        }
        #endregion

        #region 更新角色

        /// <summary>
        /// 更新角色
        /// </summary>
        [Authorize(IdentityPermissions.Roles.Update)]
        public virtual async Task<IdentityRoleDto> UpdateAsync(Guid id, IdentityRoleUpdateDto input)
        {
            return await _identityRoleAppService.UpdateAsync(id, input);
        }
        #endregion

        #region 删除角色

        /// <summary>
        /// 删除角色
        /// </summary>
        [Authorize(IdentityPermissions.Roles.Delete)]
        public virtual async Task<bool> DeleteAsync(Guid input)
        {
            try
            {
                await _identityRoleAppService.DeleteAsync(input);
                await _roleMenuRepository.DeleteListByRoleId(input);
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }

        }
        #endregion

        #region 删除角色

        /// <summary>
        /// 删除角色
        /// </summary>
        public virtual async Task<bool> DeleteAsync(List<Guid> input)
        {
            try
            {
                foreach (var id in input)
                {
                    await _identityRoleAppService.DeleteAsync(id);
                }
                await _roleMenuRepository.DeleteListByRoleIds(input);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        #endregion

        #region 获取角色信息

        /// <summary>
        /// 获取角色信息
        /// </summary>
        public virtual async Task<AbpRoleDto> GetAsync(Guid input)
        {
            var entity = await _roleRepository.GetAsync(input);

            var result = ObjectMapper.Map<IdentityRole, AbpRoleDto>(entity);
            result.Code = entity.GetProperty<string>("Code");
            result.SortIndex = entity.GetProperty<int>("SortIndex");
            result.Description = entity.GetProperty<string>("Description");

            return result;
        }
        #endregion

        #region

        public async Task<IdentityRoleDto> FindByNormalizedNameAsync(string normalizedName) {

            var result = await _identityRoleRepository.FindByNormalizedNameAsync(normalizedName);
            return ObjectMapper.Map<IdentityRole, IdentityRoleDto>(result);
        }
        #endregion
        #endregion
    }
}
