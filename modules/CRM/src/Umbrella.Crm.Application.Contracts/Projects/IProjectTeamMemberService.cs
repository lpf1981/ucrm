using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Projects
{
    public interface IProjectTeamMemberService : IApplicationService
    {
        /// <summary>
        /// 添加项目组
        /// </summary>
        /// <param name="input">添加的数据</param>
        /// <returns>返回ID</returns>
        Task<Guid> CreateAsync(CreateProjectTeamMemberDto input);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回true，否则false</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        Task<ProjectTeamMemberDto> GetAsync(Guid id);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页参数</param>
        /// <returns>返回分页列表</returns>
        Task<PagedResultDto<ProjectTeamMemberDto>> GetPagedListAsync(PagedProjectTeamMemberDto input);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>伍返回值</returns>
        Task UpdateAsync(ProjectTeamMemberDto input);
    }
}
