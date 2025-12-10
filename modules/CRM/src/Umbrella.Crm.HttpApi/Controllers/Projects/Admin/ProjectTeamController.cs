using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Crm.Projects;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Projects.Admin
{
    /// <summary>
    /// 项目控制器
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class ProjectTeamController : UmbrellaCrmController
    {
        #region Fields
        private readonly IProjectTeamAppService _projectTeamService;
        private readonly IProjectTeamMemberAppService _projectTeamMemberService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="AddressAttributeService">项目组</param>
        /// <param name="AddressAttributeMemberService">项目组成员</param>
        public ProjectTeamController(IProjectTeamAppService projectTeamService, IProjectTeamMemberAppService projectTeamMemberService)
        {
            _projectTeamService = projectTeamService;
            _projectTeamMemberService = projectTeamMemberService;
        }
        #endregion

        #region Methods

        #region 获取项目团队列表

        /// <summary>
        /// 获取项目团队列表
        /// </summary>
        /// <param name="query">查询条件</param>
        /// <returns>返回分页信息</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<ProjectTeamDto>>> GetPagedListAsync([FromQuery] PagedProjectTeamDto query)
        {
            try
            {
                var list = await _projectTeamService.GetPagedListAsync(query);

                return Result<PagedResultDto<ProjectTeamDto>>.Success(list);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ProjectTeamDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 创建项目团队

        /// <summary>
        /// 创建项目团队
        /// </summary>
        /// <param name="input">新建的数据</param>
        /// <returns>返回添加后的数据</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateProjectTeamDto input)
        {
            try
            {
                var result = await _projectTeamService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #region 更新团队

        /// <summary>
        /// 更新团队
        /// </summary>
        /// <param name="input">要修改的数据信息</param>
        /// <returns>返回修改的数据信息</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<ProjectTeamDto>> UpdateAsync([FromBody] ProjectTeamDto input)
        {
            try
            {
                var model = await _projectTeamService.GetAsync(input.Id);

                // 查询不到数据，或者数据状态是已经审核状态，不允许修改
                if (model == null)
                {
                    return Result<ProjectTeamDto>.Error(L["UpdateFailed"]);
                }

                await _projectTeamService.UpdateAsync(input);
                return Result<ProjectTeamDto>.Success(model);
            }
            catch (Exception ex)
            {
                return Result<ProjectTeamDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 获取团队详情

        /// <summary>
        /// 获取团队详情
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>返回信息</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<ProjectTeamDto>> GetAsync([FromQuery] Guid input)
        {
            try
            {
                var result = await _projectTeamService.GetAsync(input);
                return Result<ProjectTeamDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<ProjectTeamDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除团队项目

        /// <summary>
        /// 删除团队项目
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteProject([FromQuery] Guid input)
        {
            try
            {
                var entity = await _projectTeamService.GetAsync(input);
                if (entity == null)
                {
                    return Result<bool>.Error(L["UpdateFailed"]);
                }

                var result = await _projectTeamService.DeleteAsync(entity.Id);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 添加团队成员

        /// <summary>
        /// 添加团队成员
        /// </summary>
        /// <param name="input">新建的数据</param>
        /// <returns>返回添加后的数据</returns>
        [HttpPost]
        [ActionName("create-teamMember")]
        public async Task<Result<Guid>> CreateTeamMemberAsync([FromBody] CreateProjectTeamMemberDto input)
        {
            try
            {
                var team = await _projectTeamService.GetAsync(input.AddressAttributeId);
                if (team == null)
                {
                    return Result<Guid>.Error(L[""]);
                }
                if (team.ProjectTeamMembers == null || !team.ProjectTeamMembers.Any(c => c.UserId == CurrentUser.Id && c.IsManager == true))
                {
                    return Result<Guid>.Error(L[""]);
                }
                var result = await _projectTeamMemberService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #region 移除团队成员

        /// <summary>
        /// 移除团队成员
        /// </summary>
        /// <param name="input">新建的数据</param>
        /// <returns>返回添加后的数据</returns>
        [HttpPost]
        [ActionName("remove-teamMember-Async")]
        public async Task<Result<Guid>> RemoveTeamMemberAsync([FromBody] CreateProjectTeamMemberDto input)
        {
            try
            {
                var team = await _projectTeamService.GetAsync(input.AddressAttributeId);
                if (team == null)
                {
                    return Result<Guid>.Error(L[""]);
                }
                if (team.ProjectTeamMembers == null || !team.ProjectTeamMembers.Any(c => c.UserId == CurrentUser.Id && c.IsManager == true))
                {
                    return Result<Guid>.Error(L[""]);
                }
                var result = await _projectTeamMemberService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #endregion

    }
}
