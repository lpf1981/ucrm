using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Models.Systems.Api;
using Umbrella.Systems;

namespace Umbrella.Controllers.Systems.Api
{
    [ApiExplorerSettings(GroupName = "Core.Api")]
    [Route("api/systems/diy-template/[action]")]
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

        #region 使用中的装修模板

        /// <summary>
        /// 使用中的装修模板
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("used")]
        public async Task<DiyTemplatePropertyModel> GetUsedDiyTemplate([FromQuery] int type)
        {
            var diyTemplate = await _templateAppService.GetUsedTemplate((SystemTypes)type);
            return await BuildModel(diyTemplate);
        }
        #endregion

        #region 获得装修模板

        /// <summary>
        /// 获得装修模板
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get")]
        public async Task<DiyTemplatePropertyModel> GetDiyTemplate([FromQuery] Guid id)
        {
            var diyTemplate =await _templateAppService.GetAsync(id);
            return await BuildModel(diyTemplate);
        }
        #endregion

        #region 
        private async Task<DiyTemplatePropertyModel> BuildModel(TemplateDto input)
        {
            if (input == null)
            {
                return null;
            }

            DiyTemplatePropertyModel result = new DiyTemplatePropertyModel
            {
                Id = input.Id,
                Property = input.Property,
                Name = input.TemplateName,
            };

            // 查询模板下的页面
            if (input != null)
            {
                var pages = await _templatePageAppService.GetPageByTemplateId(input.Id);
                result.Home = pages.FirstOrDefault(c => c.PageName == "首页")?.Property;
                result.User = pages.FirstOrDefault(c => c.PageName == "我的")?.Property;
            }
            return result;
        }
        #endregion

        #endregion
    }
}
