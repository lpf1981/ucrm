using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Models.Systems.Admin;
using Umbrella.Systems;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Systems.Admin
{
    /// <summary>
    /// 模版页面管理
    /// </summary>
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/systems/diy-page/[action]")]
    public class TemplatePageController : UmbrellaController
    {
        #region Fields

        private readonly ITemplatePageAppService _templatePageAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="templatePageAppService">模版页面</param>
        public TemplatePageController(
            ITemplatePageAppService templatePageAppService)
        {
            _templatePageAppService = templatePageAppService;
        }

        #endregion

        #region Methods

        #region 创建装修页面
        /// <summary>
        /// 创建装修页面
        /// </summary>
        /// <param name="input">添加数据</param>
        /// <returns>数据ID</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Guid> CreateAsync([FromBody] CreateTemplatePageDto input)
        {
            return await _templatePageAppService.CreateAsync(input);
        }
        #endregion

        #region 更新装修页面

        /// <summary>
        /// 更新装修页面
        /// </summary>
        /// <param name="input">更新数据</param>
        /// <returns>成功返回true，否则false</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<bool> UpdateAsync([FromBody] TemplatePageDto input)
        {
            return await _templatePageAppService.UpdateAsync(input);
        }
        #endregion

        #region 删除装修页面

        /// <summary>
        /// 删除装修页面
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回true，否则false</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<bool> DeleteAsync([FromQuery] Guid id)
        {
            return await _templatePageAppService.DeleteAsync(id);
        }
        #endregion

        #region 获得装修页面

        /// <summary>
        /// 获得装修页面
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>装修页面</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<TemplatePageDto> GetAsync([FromQuery] Guid id)
        {
            var page = await _templatePageAppService.GetAsync(id);
            return page;
        }
        #endregion

        #region 获得装修页面列表

        /// <summary>
        /// 获得装修页面列表
        /// </summary>
        /// <param name="ids">数据ID列表</param>
        /// <returns>装修页面</returns>
        [HttpGet]
        [ActionName("get-list")]
        public async Task<List<TemplatePageDto>> GetListAsync([FromQuery] List<Guid> ids)
        {
            var list = await _templatePageAppService.GetListAsync(ids);
            return list;
        }
        #endregion

        #region  获得装修页面分页

        /// <summary>
        /// 获得装修页面分页
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<PagedResultDto<TemplatePageDto>> GetPagedListAsync([FromQuery] SearchTemplatePageModel input)
        {
            PagedTemplatePageDto page = new PagedTemplatePageDto()
            {
                MaxResultCount = input.PageSize,
                SkipCount = (input.PageNo - 1) * input.PageSize,
                PageName = input.Keyword,
                StartDate = input.CreateTime != null ? input.CreateTime[0] : null,
                EndDate = input.CreateTime != null && input.CreateTime.Count() > 1 ? input.CreateTime[1] : null,
            };

            return await _templatePageAppService.GetPagedListAsync(page);
        }
        #endregion

        #region 获得装修页面属性

        /// <summary>
        /// 获得装修页面属性
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-property")]
        public async Task<TemplatePagePropertyModel> GetProperty([FromQuery] Guid id)
        {
            var page = await _templatePageAppService.GetAsync(id);
            return new TemplatePagePropertyModel
            {
                Id = page.Id,
                Name = page.PageName,
                PreviewPicUrls = page.PreviewPicUrls,
                Property = page.Property,
                Remark = page.Remarks,
                TemplateId = page.TemplateId
            };
        }
        #endregion

        #region 更新装修页面属性

        /// <summary>
        /// 更新装修页面属性
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-property")]
        public async Task<bool> UpdateProperty([FromBody] TemplatePagePropertyUpdateModel input)
        {
            return await _templatePageAppService.UpdatePageProperty(input.Id, input.Property);
        }
        #endregion
        #endregion
    }
}
