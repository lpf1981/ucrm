using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Umbrella.Systems;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Data;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Controllers.Systems.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/systems/[controller]/[action]")]
    public class IdentitySecurityLogsController : UmbrellaController
    {
        #region Fileds
        protected IIdentitySecurityLogAppService _identitySecurityLogAppService;
        private readonly IDataFilter _dataFilter;
        #endregion

        #region Constructor
        public IdentitySecurityLogsController(IIdentitySecurityLogAppService identitySecurityLogAppService, IDataFilter dataFilter)
        {
            LocalizationResource = typeof(AccountResource);

            _identitySecurityLogAppService = identitySecurityLogAppService;
            _dataFilter = dataFilter;
        }
        #endregion

        #region Methods

        #region
        [HttpGet]
        [ActionName("get-paged-list")]
        /// <summary>
        /// 分页获取登录日志
        /// </summary>
        public virtual async Task<Result<PagedResultDto<IdentitySecurityLogDto>>> GetPagedListAsync(PagedIdentitySecurityLogDto input)
        {
            using (_dataFilter.Disable<IMultiTenant>())
            {
                var result = await _identitySecurityLogAppService.GetListAsync(input);

                return Result<PagedResultDto<IdentitySecurityLogDto>>.Success(result);
            }
        }
        #endregion


        #endregion
    }
}
