using DeviceDetectorNET.Class.Device;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Umbrella.Models.Systems.Host;
using Umbrella.Systems;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Systems.Admin
{

    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/systems/log-action/[action]")]
    public class AuditLogActionsController : UmbrellaController
    {
        #region Fileds
        protected IAuditLogActionAppService _auditLogActionAppService;
        #endregion

        #region Constructor
        public AuditLogActionsController(IAuditLogActionAppService auditLogActionAppService)
        {
            LocalizationResource = typeof(AccountResource);

            _auditLogActionAppService = auditLogActionAppService;
        }
        #endregion

        #region Methods
        [HttpGet]
        [ActionName("get-paged-list")]
        public virtual async Task<Result<PagedResultDto<AuditLogActionDto>>> GetPagedListAsync(SearchAuditLogActionRequest input)
        {
                PagedAndSortedResultRequestDto page = new PagedAndSortedResultRequestDto()
                {
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                };
                var list = await _auditLogActionAppService.GetPagedListAsync(page);
                return Result<PagedResultDto<AuditLogActionDto>>.Success(list);
        }
        #endregion
    }
}
