using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    public interface IOrganizationPostAppService : IApplicationService
    {
        /// <summary>
        /// 添加部门职位
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<Guid> CreateAsync(CreateOrganizationPostDto input);

        /// <summary>
        /// 修改部门职位
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(OrganizationPostDto input);

        /// <summary>
        /// 删除部门职位
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取职位列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<OrganizationPostDto>> GetListAsync(List<Guid> ids);

        /// <summary>
        /// 根据ID和状态获取职位列表
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="statuses"></param>
        /// <returns></returns>
        Task<List<OrganizationPostDto>> GetListByIdAndStateAsync(List<Guid>? ids, List<int>? statuses);

        /// <summary>
        /// 分页获取职位列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<OrganizationPostDto>> GetPagedListAsync(PagedDepartmentPostDto input);

        /// <summary>
        /// 获取职位详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<OrganizationPostDto> GetAsync(Guid id);

    }
}
