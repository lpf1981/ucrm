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

namespace Umbrella.Controllers.Systems.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/systems/[controller]/[action]")]
    public class MenusController : UmbrellaController
    {
        #region Fileds
        protected IMenusAppService _menusAppService;
        private readonly IDataFilter _dataFilter;
        #endregion

        #region Constructor

        /// <summary>
        /// 
        /// </summary>
        /// <param name="menusAppService"></param>
        /// <param name="roleMenuAppService"></param>
        /// <param name="dataFilter"></param>
        public MenusController(IMenusAppService menusAppService, IDataFilter dataFilter)
        {
            LocalizationResource = typeof(AccountResource);

            _menusAppService = menusAppService;
        }
        #endregion

        #region Methods

        #region 获取详情

        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<MenusDto>> GetAsync([FromQuery] Guid id)
        {
            var result = await _menusAppService.GetAsync(id);
            return Result<MenusDto>.Success(result);
        }
        #endregion

        #region 添加
        /// <summary>
        /// 添加
        /// </summary>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid?>> CreateAsync([FromBody] CreateMenusDto input)
        {
            try
            {
                var result = await _menusAppService.InsertAsync(input);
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
        public async Task<Result<bool>> UpdateAsync([FromBody] MenusDto input)
        {
            var result = await _menusAppService.UpdateAsync(input);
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
            var result = await _menusAppService.DeleteAsync(id);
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
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<MenusDto>>> GetPagedListAsync([FromQuery] PagedMenusVO input)
        {
            PagedMenusDto paged = new PagedMenusDto();
            paged.MaxResultCount = input.PageSize;
            paged.SkipCount = (input.PageNo - 1) * input.PageSize;
            paged.Name = input.Name;
            paged.MenuScopeType = input.ScopeType;
            paged.Status = input.Status;
            var result = await _menusAppService.GetPagedListAsync(paged);
            return Result<PagedResultDto<MenusDto>>.Success(result);
        }
        #endregion

        #region 获取列表

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-list")]
        public async Task<Result<List<MenusDto>>> GetListAsync([FromQuery] MenuRequestDto input)
        {
            
            if (!input.ScopeType.HasValue)
            {
                input.ScopeType = (int)MenuScopeTypes.HostManage;
            }
            var result = await _menusAppService.GetListAsync(input);
            return Result<List<MenusDto>>.Success(result);
        }
        #endregion

        #region 获取简单数据

        /// <summary>
        /// 获取简单数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-simple-list")]
        public async Task<Result<List<MenuSimpleVO>>> GetSimpleMenuList([FromQuery]int type)
        {
            var list = await _menusAppService.GetMenuListByTenant(new MenuRequestDto
            {
                ScopeType = type,
                Status = (int)CommonStatusTypes.Enable
            });
            list = _menusAppService.FilterDisableMenus(list);

            List<MenuSimpleVO> result = new List<MenuSimpleVO>();
            foreach (var dto in list ?? Enumerable.Empty<MenusDto>())
            {
                result.Add(new MenuSimpleVO() { 
                Id = dto.Id,
                Name = dto.Name,
                ParentId = dto.ParentId,
                Type = dto.MenuType
                });
            }
            return Result<List<MenuSimpleVO>>.Success(result);
        }

        #endregion

        #endregion
    }
}
