using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 项目团队成员业务类
    /// </summary>
    public class ProjectTeamMemberAppService : UmbrellaCrmAppService, IProjectTeamMemberAppService
    {
        #region Fields

        /// <summary>
        /// 项目团队成员模块
        /// </summary>
        private readonly IProjectTeamMemberRepository _projectTeamMemberRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="AddressAttributeRepository">项目模块</param>
        /// <param name="repository">项目</param>
        public ProjectTeamMemberAppService(
            IProjectTeamMemberRepository ProjectTeamMemberRepository)
        {
            _projectTeamMemberRepository = ProjectTeamMemberRepository;
        }
        #endregion

        #region Methods

        #region 添加项目组

        /// <summary>
        /// 添加项目组
        /// </summary>
        /// <param name="input">添加的数据</param>
        /// <returns>返回ID</returns>
        public async Task<Guid> CreateAsync(CreateProjectTeamMemberDto input)
        {

            var entity = ObjectMapper.Map<CreateProjectTeamMemberDto, ProjectTeamMember>(input);
            entity.TenantId = CurrentTenant.Id;
            var result = await _projectTeamMemberRepository.InsertAsync(entity);

            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回True，否则False</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                return false;
            }

            await _projectTeamMemberRepository.DeleteAsync(id);

            return true;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        public async Task<ProjectTeamMemberDto> GetAsync(Guid id)
        {
            var result = await _projectTeamMemberRepository.GetAsync(id);

            return ObjectMapper.Map<ProjectTeamMember, ProjectTeamMemberDto>(result);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页参数</param>
        /// <returns>返回分页列表</returns>
        public async Task<PagedResultDto<ProjectTeamMemberDto>> GetPagedListAsync(PagedProjectTeamMemberDto input)
        {
            var result = await _projectTeamMemberRepository.GetPagedListAsync(input.Keyword, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            var list = ObjectMapper.Map<List<ProjectTeamMember>, List<ProjectTeamMemberDto>>(result.Items);

            return new PagedResultDto<ProjectTeamMemberDto>(result.TotalCount, list);
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>伍返回值</returns>
        public async Task<bool> UpdateAsync(ProjectTeamMemberDto input)
        {
            var entity = ObjectMapper.Map<ProjectTeamMemberDto, ProjectTeamMember>(input);
            var result = await _projectTeamMemberRepository.UpdateAsync(entity);
            return result != null;
        }
        #endregion

        #endregion
    }
}
