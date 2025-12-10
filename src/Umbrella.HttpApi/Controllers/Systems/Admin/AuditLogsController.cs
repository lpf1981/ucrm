using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Models.Systems.Host;
using Umbrella.Systems;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Controllers.Systems.Admin
{
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/systems/[controller]/[action]")]
    public class AuditLogsController : UmbrellaController
    {
        #region Fileds
        protected IAuditLogAppService _auditLogAppService;
        #endregion

        #region Constructor
        public AuditLogsController(IAuditLogAppService auditLogAppService)
        {
            LocalizationResource = typeof(AccountResource);

            _auditLogAppService = auditLogAppService;
        }
        #endregion

        #region Methods

        [HttpGet]
        [ActionName("get-paged-list")]
        public virtual async Task<Result<PagedResultDto<AuditLogDto>>> GetPagedListAsync(SearchAuditLogRequest input)
        {
                PagedAuditLogDto page = new PagedAuditLogDto() {
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                    ApplicationName = input.Type,
                    UserId = input.UserId,
                    StartDate = input.CreateTime != null ? input.CreateTime[0] : null,
                    EndDate = input.CreateTime != null && input.CreateTime.Count() > 1 ? input.CreateTime[1] : null,
                };
                var list = await _auditLogAppService.GetListAsync(page);
            return Result<PagedResultDto<AuditLogDto>>.Success(list);
        }
        #endregion
    }
}
