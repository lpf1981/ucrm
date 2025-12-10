/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目的业务类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200414
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects
* │　类    名：ProjectsService
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 项目的业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class ProjectInfoAppService : UmbrellaCrmAppService, IProjectInfoAppService
    {
        #region Fields

        private readonly IProjectInfoRepository _projectInfoRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="projectInfoRepository">项目</param>
        /// <param name="AddressAttributeMemberRepository">项目团队成员</param>
        /// <param name="repository">项目</param>
        public ProjectInfoAppService(
            IProjectInfoRepository projectInfoRepository)
        {
            _projectInfoRepository = projectInfoRepository;
        }
        #endregion

        #region Methods

        #region 添加项目

        /// <summary>
        /// 添加项目
        /// </summary>
        /// <param name="input">数据实体</param>
        /// <returns>返回添加的数据ID</returns>
        public async Task<Guid> CreateAsync(CreateProjectInfoDto input)
        {
            Check.NotNullOrWhiteSpace(input.ProjectName, nameof(input.ProjectName));

            var entity = ObjectMapper.Map<CreateProjectInfoDto, ProjectInfo>(input);
            entity.TenantId = CurrentTenant.Id;
            var result = await _projectInfoRepository.InsertAsync(entity);

            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 删除项目

        /// <summary>
        /// 删除项目
        /// </summary>
        /// <param name="id">项目ID</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                return false;
            }

            await _projectInfoRepository.DeleteAsync(id);

            return true;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        public async Task<ProjectInfoDto> GetAsync(Guid id)
        {
            var result = await _projectInfoRepository.GetAsync(id);

            return ObjectMapper.Map<ProjectInfo, ProjectInfoDto>(result);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页数据</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<ProjectInfoDto>> GetPagedListAsync(PagedProjectInfoDto input)
        {
            var result = await _projectInfoRepository.GetPagedListAsync(input.Keyword ?? input.Keyword, input.UserId ?? input.UserId, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            var list = ObjectMapper.Map<List<ProjectInfo>, List<ProjectInfoDto>>(result.Items);

            return new PagedResultDto<ProjectInfoDto>(result.TotalCount, list);
        }

        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">更新的数据</param>
        /// <returns>跟新成功返回True,否则False</returns>
        public async Task<bool> UpdateAsync(ProjectInfoDto input)
        {
            var entity = ObjectMapper.Map<ProjectInfoDto, ProjectInfo>(input);
            var result = await _projectInfoRepository.UpdateAsync(entity);
            return result != null;
        }

        #endregion

        #region 按关键字查找列表

        /// <summary>
        /// 按关键字查找列表
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<List<ProjectInfoDto>> SearchProject(string key)
        {
            var list = await _projectInfoRepository.SearchProject(key);
            return  ObjectMapper.Map<List<ProjectInfo>, List<ProjectInfoDto>>(list);
        }
        #endregion

        #endregion

    }
}
