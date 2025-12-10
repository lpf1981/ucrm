using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Systems;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Controllers.Systems.Admin
{
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/systems/security-logs/[action]")]
    public class IdentitySecurityLogsController : UmbrellaController
    {
        #region Fileds
        protected IIdentitySecurityLogAppService _identitySecurityLogAppService;
        #endregion

        #region Constructor
        public IdentitySecurityLogsController(IIdentitySecurityLogAppService identitySecurityLogAppService)
        {
            LocalizationResource = typeof(AccountResource);

            _identitySecurityLogAppService = identitySecurityLogAppService;
        }
        #endregion

        #region Methods

        #region
        [HttpGet]
        [ActionName("get-paged-list")]
        /// <summary>
        /// 分页获取登录日志
        /// </summary>
        public virtual async Task<Result<PagedResultDto<IdentitySecurityLogDto>>> GetListAsync(PagedIdentitySecurityLogDto input)
        {
            var list = await _identitySecurityLogAppService.GetListAsync(input);

            return Result<PagedResultDto<IdentitySecurityLogDto>>.Success(list);
        }
        #endregion

        #endregion
    }
}
