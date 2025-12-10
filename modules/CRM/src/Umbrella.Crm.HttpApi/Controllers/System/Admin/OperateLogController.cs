using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Crm.Models.System;
using Umbrella.Crm.System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.System.Admin
{
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class OperateLogController : UmbrellaCrmController
    {
        #region Fields
        private readonly IOperateLogAppService _operateLogAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settingManager">设置管理</param>
        public OperateLogController(IOperateLogAppService operateLogAppService)
        {
            _operateLogAppService = operateLogAppService;
        }
        #endregion

        #region Method

        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<OperateLogDto>>> GetPagedListAsync([FromQuery] SearchOperateLogModel input)
        {
            try
            {
                PagedOperateLogDto search = new PagedOperateLogDto
                {
                    DataId = input.DataId,
                    DataIType = input.DataType,
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                };
                var pageResult = await _operateLogAppService.GetPagedListAsync(search);
                return Result<PagedResultDto<OperateLogDto>>.Success(pageResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<OperateLogDto>>.Error(ex.Message);
            }
    }
    #endregion
}
}
