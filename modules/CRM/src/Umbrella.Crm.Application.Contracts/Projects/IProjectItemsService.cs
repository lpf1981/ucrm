using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Projects
{
    public interface IProjectItemsService : IApplicationService
    {
        /// <summary>
        /// 添加项目关联项
        /// </summary>
        /// <param name="input">数据实体</param>
        /// <returns>返回添加的数据ID</returns>
        Task<Guid> CreateAsync(CreateProjectItemsDto input);

        /// <summary>
        /// 删除项目关联项
        /// </summary>
        /// <param name="id">关联项ID</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        Task<ProjectItemsDto> GetAsync(Guid id);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页数据</param>
        /// <returns>返回分页数据</returns>
        Task<PagedResultDto<ProjectItemsDto>> GetPagedListAsync(PagedProjectItemsDto input);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="input">更新的数据</param>
        /// <returns>跟新成功返回true,否则false</returns>
        Task UpdateAsync(ProjectItemsDto input);
    }
}
