using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Models.Systems.Host;
using Umbrella.Systems;
using Volo.Abp.Account.Localization;

namespace Umbrella.Controllers.Systems.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/systems/[controller]/[action]")]
    public class SettingsController : UmbrellaController
    {
        #region Fileds
        protected ISettingAppService _settingAppService;
        #endregion

        #region Constructor
        public SettingsController(ISettingAppService settingAppService)
        {
            LocalizationResource = typeof(AccountResource);

            _settingAppService = settingAppService;
        }
        #endregion

        #region Methods

        #region
        [HttpGet]
        [ActionName("get-async")]
        public virtual async Task<Result<List<SettingDto>>> GetAsync()
        {
            var result = await _settingAppService.GetAsync();

            return Result<List<SettingDto>>.Success(result);
        }
        #endregion

        #region

        [HttpPut]
        [ActionName("update-async")]
        public virtual async Task<Result<bool>>UpdateAsync(UpdateSettingDto input)
        {
            await _settingAppService.UpdateAsync(input);
            return Result<bool>.Success(true);
        }
        #endregion

        #endregion
    }
}
