/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目关联任务的业务类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221116
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects
* │　类    名：ProjectItemsService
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
    /// 项目关联任务的业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class ProjectItemsAppService : UmbrellaCrmAppService, IProjectItemsAppService
    {
        #region Fields

        /// <summary>
        /// 项目模块
        /// </summary>
        private readonly IProjectModuleRepository _projectModuleRepository;
        private readonly IProjectItemsRepository _projectItemsRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="projectModuleRepository">项目模块</param>
        /// <param name="repository">项目</param>
        public ProjectItemsAppService(
            IProjectModuleRepository projectModuleRepository,
            IProjectItemsRepository projectItemsRepository)
        {
            _projectModuleRepository = projectModuleRepository;
            _projectItemsRepository = projectItemsRepository;
        }
        #endregion

        #region Methods

        #region 创建

        /// <summary>
        /// 创建
        /// </summary>
        /// <param name="input">要添加的数据</param>
        /// <returns>返回数据ID</returns>
        public async Task<Guid> CreateAsync(CreateProjectItemsDto input)
        {
            Check.NotNullOrWhiteSpace(input.ItemName, nameof(input.ItemName));

            var entity = ObjectMapper.Map<CreateProjectItemsDto, ProjectItems>(input);
            entity.TenantId = CurrentTenant.Id;
            var result = await _projectItemsRepository.InsertAsync(entity);

            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回true,否则false</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                return false;
            }

            await _projectItemsRepository.DeleteAsync(id);

            return true;
        }
        #endregion

        #region 获取详情

        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回详情</returns>
        public async Task<ProjectItemsDto> GetAsync(Guid id)
        {
            var result = await _projectItemsRepository.GetAsync(id);

            return ObjectMapper.Map<ProjectItems, ProjectItemsDto>(result);
        }
        #endregion

        public async Task<PagedResultDto<ProjectItemsDto>> GetPagedListAsync(PagedProjectItemsDto input)
        {
            var result = await _projectItemsRepository.GetPagedListAsync(input.Keyword, input.ProjectId,input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            var list = ObjectMapper.Map<List<ProjectItems>, List<ProjectItemsDto>>(result.Items);

            return new PagedResultDto<ProjectItemsDto>(result.TotalCount, list);
        }

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>

        public async Task UpdateAsync(ProjectItemsDto input)
        {
            var entity = ObjectMapper.Map<ProjectItemsDto, ProjectItems>(input);
            await _projectItemsRepository.UpdateAsync(entity);
        }
        #endregion

        #endregion
    }
}
