using System;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 项目团队业务类
    /// </summary>
    public class ProjectTeamAppService : UmbrellaCrmAppService, IProjectTeamAppService
    {
        #region Fields

        /// <summary>
        /// 项目团队模块
        /// </summary>
        private readonly IProjectTeamRepository _projectTeamRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="projectTeamRepository">项目模块</param>
        /// <param name="repository">项目</param>
        public ProjectTeamAppService(
            IProjectTeamRepository projectTeamRepository)
        {
            _projectTeamRepository = projectTeamRepository;
        }
        #endregion

        #region Methods

        #region 添加项目组

        /// <summary>
        /// 添加项目组
        /// </summary>
        /// <param name="input">添加的数据</param>
        /// <returns>返回ID</returns>
        public async Task<Guid> CreateAsync(CreateProjectTeamDto input)
        {
            Check.NotNullOrWhiteSpace(input.TeamName, nameof(input.TeamName));

            var entity = ObjectMapper.Map<CreateProjectTeamDto, ProjectTeam>(input);
            entity.TenantId = CurrentTenant.Id;
            var result = await _projectTeamRepository.InsertAsync(entity);

            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回true，否则false</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                return false;
            }

            await _projectTeamRepository.DeleteAsync(id);

            return true;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        public async Task<ProjectTeamDto> GetAsync(Guid id)
        {
            var result = await _projectTeamRepository.GetAsync(id);

            return ObjectMapper.Map<ProjectTeam, ProjectTeamDto>(result);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<PagedResultDto<ProjectTeamDto>> GetPagedListAsync(PagedProjectTeamDto input)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>

        public async Task<bool> UpdateAsync(ProjectTeamDto input)
        {
            var entity = ObjectMapper.Map<ProjectTeamDto, ProjectTeam>(input);
            var result = await _projectTeamRepository.UpdateAsync(entity);
            return result != null;
        }
        #endregion

        #endregion
    }
}
