using Microsoft.AspNetCore.Mvc;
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
    [Route("host/systems/log-action/[action]")]
    public class AuditLogActionsController : UmbrellaController
    {
        #region Fileds
        protected IAuditLogActionAppService _auditLogActionAppService;
        private readonly IDataFilter _dataFilter;
        #endregion

        #region Constructor
        public AuditLogActionsController(IAuditLogActionAppService auditLogActionAppService, IDataFilter dataFilter)
        {
            LocalizationResource = typeof(AccountResource);

            _auditLogActionAppService = auditLogActionAppService;
            _dataFilter = dataFilter;
        }
        #endregion

        #region Methods
        [HttpGet]
        [ActionName("get-paged-list")]
        public virtual async Task<Result<PagedResultDto<AuditLogActionDto>>> GetPagedListAsync(SearchAuditLogActionRequest input)
        {
            using (_dataFilter.Disable<IMultiTenant>())
            {
                PagedAndSortedResultRequestDto page = new PagedAndSortedResultRequestDto()
                {
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                };
                var result = await _auditLogActionAppService.GetPagedListAsync(page);

                return Result<PagedResultDto<AuditLogActionDto>>.Success(result);
            }
        }
        #endregion
    }
}
