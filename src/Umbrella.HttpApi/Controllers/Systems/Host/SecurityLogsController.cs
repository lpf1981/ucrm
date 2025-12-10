using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Umbrella.Models.Systems.Host;
using Umbrella.Systems;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Controllers.Systems.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/systems/[controller]/[action]")]
    public class SecurityLogsController : UmbrellaController
    {
        #region Fileds
        protected ISecurityLogAppService _securityLogAppService;
        private readonly IDataFilter _dataFilter;
        #endregion

        #region Constructor
        public SecurityLogsController(ISecurityLogAppService securityLogAppService, IDataFilter dataFilter)
        {
            LocalizationResource = typeof(AccountResource);

            _securityLogAppService = securityLogAppService;
            _dataFilter = dataFilter;
        }
        #endregion

        #region Methods

        [HttpGet]
        [ActionName("get-paged-list")]
        public virtual async Task<PagedResultDto<AuditLogDto>> GetPagedListAsync(SearchSecurityLogRequest input)
        {
            using (_dataFilter.Disable<IMultiTenant>())
            {
                PagedAuditLogDto page = new PagedAuditLogDto()
                {
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                    ApplicationName = input.Type,
                    UserId = input.UserId,
                    StartDate = input.CreateTime != null ? input.CreateTime[0] : null,
                    EndDate = input.CreateTime != null && input.CreateTime.Count() > 1 ? input.CreateTime[1] : null,
                };
                var list = await _securityLogAppService.get(page);
                return list;
            }
        }
        #endregion
    }
}
