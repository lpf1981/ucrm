/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目控制器
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200527
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Controllers.Projects.Admin
* │　类    名：CustomerController
* └──────────────────────────────────────────────────────────────┘
*/
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Projects;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Projects.Admin
{
    /// <summary>
    /// 项目控制器
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class ProjectController : UmbrellaCrmController
    {
        #region Fields
        private readonly IProjectInfoAppService _projectInfoService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="projectsService">项目</param>
        public ProjectController(IProjectInfoAppService projectInfoService)
        {
            _projectInfoService = projectInfoService;
        }
        #endregion

        #region Methods

        #region 获取项目列表

        /// <summary>
        /// 按条件获取列表
        /// </summary>
        /// <param name="query">查询条件</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<ProjectInfoDto>>> GetPagedListAsync([FromQuery] PagedProjectInfoDto query)
        {
            try
            {
                var list = await _projectInfoService.GetPagedListAsync(query);

                return Result<PagedResultDto<ProjectInfoDto>>.Success(list);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ProjectInfoDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 创建项目

        /// <summary>
        /// 创建项目
        /// </summary>
        /// <param name="input">新建的数据</param>
        /// <returns>返回添加后的数据</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateProject([FromBody] CreateProjectInfoDto input)
        {
            try
            {
                var result = await _projectInfoService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #region 更新

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要修改的数据信息</param>
        /// <returns>返回修改的数据信息</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateProject([FromBody] ProjectInfoDto input)
        {
            try
            {
                var model = await _projectInfoService.GetAsync(input.Id);

                // 查询不到数据，或者数据状态是已经审核状态，不允许修改
                if (model == null || model.ProjectState == ProjectStateTypes.Closeed)
                {
                    return Result<bool>.Error(L["UpdateFailed"]);
                }

                var result = await _projectInfoService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 获取详情

        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>返回信息</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<ProjectInfoDto>> GetAsync([FromQuery] Guid input)
        {
            try
            {
                var result = await _projectInfoService.GetAsync(input);
                return Result<ProjectInfoDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<ProjectInfoDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除项目

        /// <summary>
        /// 删除项目
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteProject([FromQuery]Guid input)
        {
            try
            {
                var reslut = await _projectInfoService.GetAsync(input);
                if (reslut == null || reslut.ProjectState != ProjectStateTypes.PreProject)
                {
                    return Result<bool>.Error(L["UpdateFailed"]);
                }

                var result = await _projectInfoService.DeleteAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 查询项目

        /// <summary>
        /// 按条件获取列表
        /// </summary>
        /// <param name="query">查询条件</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("search-project")]
        public async Task<Result<List<ProjectInfoDto>>> SearchProject([FromQuery] string query)
        {
            try
            {
                var list = await _projectInfoService.SearchProject(query);

                return Result<List<ProjectInfoDto>>.Success(list);
            }
            catch (Exception ex)
            {
                return Result<List<ProjectInfoDto>>.Error(ex.Message);
            }
        }
        #endregion

        #endregion
    }
}
