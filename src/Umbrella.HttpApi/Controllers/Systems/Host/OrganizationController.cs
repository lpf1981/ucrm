using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Models.Systems.Host;
using Umbrella.Systems;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Systems.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/systems/[controller]/[action]")]
    public class OrganizationController : UmbrellaController
    {
        #region Fileds
        private readonly IOrganizationUnitAppService _orgAppService;
        private readonly IOrganizationPostAppService _postAppService;
        #endregion

        #region Constructor
        public OrganizationController(IOrganizationUnitAppService orgAppService,
            IOrganizationPostAppService postAppService)
        {
            LocalizationResource = typeof(AccountResource);

            _orgAppService = orgAppService;
            _postAppService = postAppService;
        }
        #endregion

        #region Methods

        #region 创建部门

        /// <summary>
        /// 创建部门
        /// </summary>
        /// <param name="createReqVO"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateOrganizationUnitDto input)
        {
            var result = await _orgAppService.CreateAsync(input);
            return Result<Guid>.Success(result);
        }
        #endregion

        #region 更新部门

        /// <summary>
        /// 更新部门
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] OrganizationUnitDto input)
        {
            var result = await _orgAppService.UpdateAsync(input);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 删除部门

        /// <summary>
        /// 删除部门
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            var result = await _orgAppService.DeleteAsync(id);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 获取部门列表
        /// <summary>
        /// 获取部门列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<List<OrganizationUnitDto>>> GetPagedListAsync([FromQuery] SearchDepartmentRequest input)
        {
            //获取数据列表
            var result = await _orgAppService.GetListAsync(input.Name, (int)CommonStatusTypes.Enable);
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
            var result = await _orgAppService.GetListAsync(null, (int)CommonStatusTypes.Enable);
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

        #region 获得部门信息

        /// <summary>
        /// 获得部门信息
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<OrganizationUnitDto>> GetAsync([FromQuery] Guid id)
        {
            var dept = await _orgAppService.GetAsync(id);
            return Result<OrganizationUnitDto>.Success(dept);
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
