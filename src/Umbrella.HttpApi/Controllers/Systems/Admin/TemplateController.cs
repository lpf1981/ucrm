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
    /// 模版管理
    /// </summary>
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/systems/[controller]/[action]")]
    public class TemplateController : UmbrellaController
    {
        #region Fields

        private readonly ITemplateAppService _templateAppService;
        private readonly ITemplatePageAppService _templatePageAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="templateAppService">模版</param>
        public TemplateController(
            ITemplateAppService templateAppService,
            ITemplatePageAppService templatePageAppService)
        {
            _templateAppService = templateAppService;
            _templatePageAppService = templatePageAppService;
        }

        #endregion

        #region Methods

        #region 创建装修模板

        /// <summary>
        /// 创建装修模板
        /// </summary>
        /// <param name="input">添加数据</param>
        /// <returns>返回数据ID</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Guid> CreateAsync([FromBody] CreateTemplateDto input)
        {
            return await _templateAppService.CreateAsync(input);
        }
        #endregion

        #region 更新装修模板

        /// <summary>
        /// 更新装修模板
        /// </summary>
        /// <param name="input">更新的数据</param>
        /// <returns>成功返回True，否则False</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<bool> UpdateAsync([FromBody] TemplateDto input)
        {
            return await _templateAppService.UpdateAsync(input);
        }
        #endregion

        #region 使用装修模板

        /// <summary>
        /// 使用装修模板
        /// </summary>
        /// <param name="id">模版ID</param>
        /// <returns>成功返回True，否则False</returns>
        [HttpPut]
        [ActionName("use-template")]
        public async Task<bool> UseTemplate([FromBody] Guid id)
        {
            return await _templateAppService.UseTemplate(id);
        }
        #endregion

        #region 删除装修模板

        /// <summary>
        /// 删除装修模板
        /// </summary>
        /// <param name="id">模版ID</param>
        /// <returns>成功返回True，否则False</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<bool> DeleteAsync([FromQuery] Guid id)
        {
            return await _templateAppService.DeleteAsync(id);
        }
        #endregion

        #region 获得装修模板

        /// <summary>
        /// 获得装修模板
        /// </summary>
        /// <param name="id">模版ID</param>
        /// <returns>模板</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<TemplateDto> GetAsync([FromQuery] Guid id)
        {
            var template = await _templateAppService.GetAsync(id);
            return template;
        }
        #endregion

        #region 获得装修模板分页

        /// <summary>
        /// 获得装修模板分页
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<PagedResultDto<TemplateDto>> GetPagedListAsync([FromQuery] SearchTemplateModel input)
        {
            PagedTemplateDto page = new PagedTemplateDto()
            {
                MaxResultCount = input.PageSize,
                SkipCount = (input.PageNo - 1) * input.PageSize,
                TemplateName = input.Keyword,
                TypeId = input.TypeId,
                StartDate = input.CreateTime != null ? input.CreateTime[0] : null,
                EndDate = input.CreateTime != null && input.CreateTime.Count() > 1 ? input.CreateTime[1] : null,
                UsedStartTime = input.UsedTime != null ? input.UsedTime[0] : null,
                UsedEndTime = input.UsedTime != null && input.UsedTime.Count() > 1 ? input.UsedTime[1] : null,
                Used = input.Used
            };

            return await _templateAppService.GetPagedListAsync(page);
        }
        #endregion

        #region 获得装修模板属性
        /// <summary>
        /// 获得装修模板属性
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-property")]
        public async Task<TemplatePropertyModel> GetProperty([FromQuery] Guid id)
        {
            var template = await _templateAppService.GetAsync(id);
            var pages = await _templatePageAppService.GetPageByTemplateId(id);
            TemplatePropertyModel result = new TemplatePropertyModel();
            if (template != null)
            {
                result.Id = template.Id;
                result.Property = template.Property == null ? "{}" : template.Property.ToString();
            }
            if (pages != null)
            {
                result.Pages = new List<TemplatePagePropertyModel>();
                foreach (var page in pages)
                {
                    TemplatePagePropertyModel proper = new TemplatePagePropertyModel()
                    {
                        Id = page.Id,
                        Property = page.Property
                    };
                    result.Pages.Add(proper);
                }
            }
            return result;
        }
        #endregion

        #region 更新装修模板属性
        /// <summary>
        /// 更新装修模板属性
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-property")]
        public async Task<bool> updateProperty([FromBody] TemplatePropertyUpdateModel input)
        {
            return await _templateAppService.UpdateTemplateProperty(input.Id, input.Property);
        }
        #endregion

        #region 使用模版

        /// <summary>
        /// 使用模版
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("use-async")]
        public async Task<bool> UseAsync([FromBody] Guid id)
        {
            var result = await _templateAppService.UseTemplate(id);
            return result;
        }

        #endregion

        #endregion
    }
}
