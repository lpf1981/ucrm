using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    public interface IOrganizationUnitAppService : IApplicationService
    {
        /// <summary>
        /// 获取组织机构树结构
        /// </summary>
        /// <returns></returns>
        Task<List<TreeDto>> GetTreeAsync();

        /// <summary>
        /// 获取组织机构
        /// </summary>
        Task<OrganizationUnitDto> GetAsync(Guid input);

        /// <summary>
        /// 创建组织机构
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<Guid> CreateAsync(CreateOrganizationUnitDto input);

        /// <summary>
        /// 删除组织机构
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(Guid input);

        /// <summary>
        /// 编辑组织机构
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(OrganizationUnitDto input);

        /// <summary>
        /// 向组织机构添加角色
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task AddRoleToOrganizationUnitAsync(CreateRoleToOrganizationUnitDto input);

        /// <summary>
        /// 向组织机构删除角色
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task RemoveRoleFromOrganizationUnitAsync(RemoveRoleToOrganizationUnitDto input);

        /// <summary>
        /// 向组织机构添加用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task AddUserToOrganizationUnitAsync(CreateUserToOrganizationUnitDto input);

        /// <summary>
        /// 向组织机构删除用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task RemoveUserFromOrganizationUnitAsync(RemoveUserToOrganizationUnitDto input);

        /// <summary>
        /// 分页获取组织机构下用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="BusinessException"></exception>
        Task<PagedResultDto<OrganizationUnitUserDto>> GetUsersAsync(PagedOrganizationUnitUserDto input);

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        Task<List<OrganizationUnitDto>> GetListAsync(string name, int? status);

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        Task<List<OrganizationUnitDto>> GetListAsync(List<Guid> ids);

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        Task<Dictionary<Guid, List<string>>> GetListByUserAsync(List<Guid> userIds);

        /// <summary>
        /// 分页获取组织机构下角色
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="BusinessException"></exception>
        Task<PagedResultDto<OrganizationUnitRoleDto>> GetRolesAsync(PagedOrganizationUnitRoleDto input);

        /// <summary>
        /// 获取不在组织机构的用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="BusinessException"></exception>
        Task<PagedResultDto<OrganizationUnitMapUserDto>> GetUnAddUsersAsync(PagedOrganizationUnitMapUserDto input);

        /// <summary>
        /// 获取不在组织机构的角色
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="BusinessException"></exception>
        Task<PagedResultDto<OrganizationUnitMapRoleDto>> GetUnAddRolessAsync(PagedOrganizationUnitMapRoleDto input);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        Task<PagedResultDto<OrganizationUnitDto>> GetPagedListAsync(PagedOrganizationUnitDto input);

        /// <summary>
        /// 验证数据
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        Task ValidateDeptListAsync(List<Guid> ids);
    }
}
