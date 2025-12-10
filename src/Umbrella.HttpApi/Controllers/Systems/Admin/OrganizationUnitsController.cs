using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Models.Systems.Host;
using Umbrella.Systems;
using Volo.Abp;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;

namespace Umbrella.Controllers.Systems.Admin
{
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/systems/[controller]/[action]")]
    public class OrganizationUnitsController : UmbrellaController
    {
        #region Fileds
        protected IOrganizationUnitAppService _organizationUnitAppService;
        private readonly IOrganizationPostAppService _postAppService;
        #endregion

        #region Constructor
        public OrganizationUnitsController(IOrganizationUnitAppService organizationUnitAppService, IOrganizationPostAppService postAppService)
        {
            LocalizationResource = typeof(AccountResource);

            _organizationUnitAppService = organizationUnitAppService;
            _postAppService = postAppService;
        }
        #endregion

        #region Methods

        #region 获取树形结构

        /// <summary>
        /// 获取树形结构
        /// </summary>
        [HttpGet]
        [ActionName("get-tree-async")]
        public virtual async Task<Result<List<TreeDto>>> GetTreeAsync()
        {
            var list = await _organizationUnitAppService.GetTreeAsync();
            return Result<List<TreeDto>>.Success(list);
        }
        #endregion

        #region 获取详情

        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<OrganizationUnitDto>> GetAsync([FromQuery] Guid id)
        {
            var result = await _organizationUnitAppService.GetAsync(id);
            return Result<OrganizationUnitDto>.Success(result);
        }
        #endregion

        #region 添加
        /// <summary>
        /// 添加
        /// </summary>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid?>> CreateAsync([FromBody] CreateOrganizationUnitDto input)
        {
            try
            {
                var result = await _organizationUnitAppService.CreateAsync(input);
                return Result<Guid?>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid?>.Error(ex.Message);
            }

        }
        #endregion

        #region 更新
        /// <summary>
        /// 更新
        /// </summary>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync(OrganizationUnitDto input)
        {
            var result = await _organizationUnitAppService.UpdateAsync(input);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 删除
        /// <summary>
        /// 删除
        /// </summary>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync(Guid id)
        {
            var result = await _organizationUnitAppService.DeleteAsync(id);

            return Result<bool>.Success(result);
        }
        #endregion

        #region 分页获取

        /// <summary>
        /// 分页获取
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-page-list")]
        public async Task<Result<PagedResultDto<OrganizationUnitDto>>> GetPagedListAsync([FromQuery] PagedOrganizationUnitDto input)
        {
            var result = await _organizationUnitAppService.GetPagedListAsync(input);

            return Result<PagedResultDto<OrganizationUnitDto>>.Success(result);
        }
        #endregion

        #region 获取部门列表
        /// <summary>
        /// 获取部门列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-list-async")]
        public async Task<Result<List<OrganizationUnitDto>>> GetPagedListAsync([FromQuery] SearchDepartmentRequest input)
        {
            //获取数据列表
            var result = await _organizationUnitAppService.GetListAsync(input.Name, (int)CommonStatusTypes.Enable);
            return Result<List<OrganizationUnitDto>>.Success(result);
        }
        #endregion

        #region 获取部门精简信息列表
        /// <summary>
        /// 获取部门精简信息列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-simple-list")]
        public async Task<Result<List<DepartmentSimpleDto>>> GetSimpleList()
        {
            var result = await _organizationUnitAppService.GetListAsync(null, (int)CommonStatusTypes.Enable);
            List<DepartmentSimpleDto> list = new List<DepartmentSimpleDto>();
            foreach (var m in result)
            {
                list.Add(new DepartmentSimpleDto
                {
                    Name = m.DisplayName,
                    Id = m.Id,
                    ParentId = m.ParentId
                });
            }

            return Result<List<DepartmentSimpleDto>>.Success(list);
        }
        #endregion

        #region 创建岗位

        /// <summary>
        /// 创建岗位
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("create-post-async")]
        public async Task<Result<Guid>> CreatePostAsync([FromBody] CreateOrganizationPostDto input)
        {
            var postId = await _postAppService.CreateAsync(input);
            return Result<Guid>.Success(postId);
        }
        #endregion

        #region 修改岗位
        /// <summary>
        /// 修改岗位
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-post-async")]
        public async Task<Result<bool>> UpdatePostAsync([FromBody] OrganizationPostDto input)
        {
            var result = await _postAppService.UpdateAsync(input);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 删除岗位

        /// <summary>
        /// 删除岗位
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("delete-post-async")]
        public async Task<Result<bool>> DeletePostAsync([FromQuery] Guid id)
        {
            var result = await _postAppService.DeleteAsync(id);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 获得岗位信息

        /// <summary>
        /// 获得岗位信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-post-async")]
        public async Task<Result<OrganizationPostDto>> GetPostAsync([FromQuery] Guid id)
        {
            var result = await _postAppService.GetAsync(id);
            return Result<OrganizationPostDto>.Success(result);
        }
        #endregion

        #region 获取岗位全列表
        /// <summary>
        /// 获取岗位全列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-post-simple-list")]
        public async Task<Result<List<OrganizationPostSimpleDto>>> GetSimplePostList()
        {
            // 获得岗位列表，只要开启状态的
            var result = await _postAppService.GetListByIdAndStateAsync(null, new List<int>() { (int)CommonStatusTypes.Enable });
            // 排序后，返回给前端
            result.OrderBy(c => c.SortIndex);
            List<OrganizationPostSimpleDto> list = new List<OrganizationPostSimpleDto>();
            foreach (var item in list)
            {
                list.Add(new OrganizationPostSimpleDto
                {
                    Id = item.Id,
                    Name = item.Name,
                });
            }
            return Result<List<OrganizationPostSimpleDto>>.Success(list);
        }
        #endregion

        #region 获得岗位分页列表
        /// <summary>
        /// 获得岗位分页列表
        /// </summary>
        /// <param name="PostPageReqVO"></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-post-paged-async")]
        public async Task<Result<PagedResultDto<OrganizationPostDto>>> GetPostPagedAsync([FromQuery] SearchOrganizationPostRequest input)
        {
            //获取数据列表
            PagedDepartmentPostDto page = new PagedDepartmentPostDto()
            {
                MaxResultCount = input.PageSize,
                SkipCount = (input.PageNo - 1) * input.PageSize,
                Code = input.Code,
                Name = input.Name,
                Sorting = input.Sorting,
                Status = input.Status,
                StartDate = input.CreateTime != null ? input.CreateTime[0] : null,
                EndDate = input.CreateTime != null && input.CreateTime.Count() > 1 ? input.CreateTime[1] : null,
            };
            var result = await _postAppService.GetPagedListAsync(page);

            return Result<PagedResultDto<OrganizationPostDto>>.Success(result);
        }
        #endregion

        #endregion
    }
}
