using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Models.Systems.Api;
using Umbrella.Systems;

namespace Umbrella.Controllers.Systems.Api
{
    [ApiExplorerSettings(GroupName = "Core.Api")]
    [Route("api/systems/diy-page/[action]")]
    public class TemplatePageController : UmbrellaController
    {
        #region Fields
        private readonly ITemplatePageAppService _templatePageAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="templateAppService">模版</param>
        public TemplatePageController(
            ITemplatePageAppService templatePageAppService)
        {
            _templatePageAppService = templatePageAppService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// 获得装修页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get")]
        public async Task<DiyPagePropertyModel> GetDiyPage([FromQuery] Guid id)
        {
            var diyPage = await _templatePageAppService.GetAsync(id);
            return new DiyPagePropertyModel
            {
                Id = id,
                Name = diyPage.PageName,
                Property = diyPage.Property
            };
        }
        #endregion
    }
}
