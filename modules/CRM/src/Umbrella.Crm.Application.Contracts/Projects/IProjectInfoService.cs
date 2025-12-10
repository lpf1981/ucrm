using AutoMapper.Internal.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Projects
{
    public interface IProjectInfoService : IApplicationService
    {

        /// <summary>
        /// 添加项目
        /// </summary>
        /// <param name="input">数据实体</param>
        /// <returns>返回添加的数据ID</returns>
        Task<Guid> CreateAsync(CreateProjectInfoDto input);

        /// <summary>
        /// 删除项目
        /// </summary>
        /// <param name="id">项目ID</param>
        /// <returns>成功返回True,否则False</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        Task<ProjectInfoDto> GetAsync(Guid id);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页数据</param>
        /// <returns>返回分页数据</returns>
        Task<PagedResultDto<ProjectInfoDto>> GetPagedListAsync(PagedProjectInfoDto input);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="input">更新的数据</param>
        /// <returns>跟新成功返回True,否则False</returns>
        Task<bool> UpdateAsync(ProjectInfoDto input);

        Task<List<ProjectInfoDto>> SearchProject(string key);
    }
}
