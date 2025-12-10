using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace Umbrella.Systems
{
    //[Authorize(Policy = UmbrellaPermissions.SystemManagement.Setting)]
    [RemoteService(IsEnabled = false)]
    public class SettingAppService : ApplicationService, ISettingAppService
    {
        #region Fields

        private readonly ISettingDefinitionManager _settingDefinitionManager;
        private readonly ISettingManager _settingManager;
        private readonly IStringLocalizerFactory _factory;
        #endregion

        #region Constructor

        public SettingAppService(
            ISettingDefinitionManager settingDefinitionManager,
            ISettingManager settingManager,
            IStringLocalizerFactory factory)
        {
            _settingDefinitionManager = settingDefinitionManager;
            _settingManager = settingManager;
            _factory = factory;
        }
        #endregion

        #region Methods

        public virtual async Task<List<SettingDto>> GetAsync()
        {
            var allSettings =await _settingDefinitionManager.GetAllAsync();
            var settings = allSettings
                .Where(e => e.Properties.ContainsKey("Setting.Group")).ToList();

            var settingOutput = settings
                .GroupBy(e => e.Properties["Setting.Group"].ToString()).Select(s =>
                    new SettingDto
                    {
                        Group = s.Key,
                        GroupDisplayName = _factory.CreateDefaultOrNull()[s.Key]
                    }).ToList();

            foreach (var item in settingOutput)
            {
                var currentSettings = settings.Where(e => e.Properties.ContainsValue(item.Group));
                foreach (var itemDefinition in currentSettings)
                {
                    var value = await SettingProvider.GetOrNullAsync(itemDefinition.Name);
                    var type = itemDefinition.Properties
                        .FirstOrDefault(f => f.Key == "Type").Value
                        .ToString();

                    item.SettingItemOutput.Add(new SettingItemDto(
                        itemDefinition.Name,
                        itemDefinition.DisplayName?.Localize(_factory),
                        value,
                        type,
                        itemDefinition.Description?.Localize(_factory)));
                }
            }

            return await Task.FromResult(settingOutput);
        }

        public virtual async Task UpdateAsync(UpdateSettingDto input)
        {
            foreach (var kv in input.Values)
            {
                // The key of the settingValues is in camel_Case, like "setting_Abp_Localization_DefaultLanguage",
                // change it to "Abp.Localization.DefaultLanguage" form
                if (!kv.Key.StartsWith("setting_"))
                {
                    continue;
                }

                string name = kv.Key.RemovePreFix("setting_");
                var setting =await _settingDefinitionManager.GetOrNullAsync(name);
                if (setting == null)
                {
                    continue;
                }

                await SetSetting(setting, kv.Value);
            }
        }

        private Task SetSetting(SettingDefinition setting, string value)
        {
            if (setting.Providers.Any(p => p == UserSettingValueProvider.ProviderName))
            {
                return _settingManager.SetForCurrentUserAsync(setting.Name, value);
            }

            if (setting.Providers.Any(p => p == TenantSettingValueProvider.ProviderName))
            {
                return _settingManager.SetForCurrentTenantAsync(setting.Name, value);
            }


            return _settingManager.SetGlobalAsync(setting.Name, value);
        }

        #endregion
    }
}
