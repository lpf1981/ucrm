using Microsoft.Extensions.Localization;
using System.Threading.Tasks;
using Umbrella.Crm.Configurations;
using Umbrella.Crm.Settings;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.SettingManagement;
using Volo.Abp.Settings;

namespace Umbrella.Crm.System
{
    //[Authorize(Policy = UmbrellaPermissions.SystemManagement.Setting)]
    [RemoteService(IsEnabled = false)]
    public class CrmSettingAppService : ApplicationService, ICrmSettingAppService
    {
        #region Fields

        private readonly ISettingDefinitionManager _settingDefinitionManager;
        private readonly ISettingManager _settingManager;
        private readonly IStringLocalizerFactory _factory;
        #endregion

        #region Constructor

        public CrmSettingAppService(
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

        public async Task<ContractSettins> GetContractAsync()
        {
            ContractSettins confing = new ContractSettins();
            //var setting = await _settingManager.GetAllForCurrentTenantAsync();
            var notifyStr = await _settingManager.GetOrNullForCurrentTenantAsync(ContractSettingNames.NotifyEnabled);
            confing.NotifyEnabled = bool.TryParse(notifyStr, out var notifyBool) && notifyBool;
            var notifyDays = await _settingManager.GetOrNullForCurrentTenantAsync(ContractSettingNames.NotifyDays);
            confing.NotifyDays = int.TryParse(notifyDays,out var _notifyDays) ? _notifyDays : 0;
            return confing;
        }

        public async Task<bool> SetContractAsync(ContractSettins input)
        {
            await _settingManager.SetForCurrentTenantAsync(ContractSettingNames.NotifyEnabled, input.NotifyEnabled.ToString().ToLower());
            await _settingManager.SetForCurrentTenantAsync(ContractSettingNames.NotifyDays, input.NotifyDays.ToString());
            return true;
        }


        public async Task<CustomerSettings> GetCustomerAsync()
        {
            var cu = CurrentTenant.Id;
            CustomerSettings confing = new CustomerSettings();
            var notifyStr = await _settingManager.GetOrNullForCurrentTenantAsync(CustomerSettingNames.NotifyEnabled);
            confing.NotifyEnabled = bool.TryParse(notifyStr, out var notifyBool) && notifyBool;

            var notifyDays = await _settingManager.GetOrNullForCurrentTenantAsync(CustomerSettingNames.NotifyDays);
            confing.NotifyDays = int.TryParse(notifyDays, out var _notifyDays) ? _notifyDays : 0;

            var numberOfCustomers = await _settingManager.GetOrNullForCurrentTenantAsync(CustomerSettingNames.NumberOfCustomers);
            confing.NumberOfCustomers = int.TryParse(numberOfCustomers, out var _numberOfCustomers) ? _numberOfCustomers : 0;

            var dealExpireDays = await _settingManager.GetOrNullForCurrentTenantAsync(CustomerSettingNames.DealExpireDays);
            confing.DealExpireDays = int.TryParse(dealExpireDays, out var _dealExpireDays) ? _dealExpireDays : 0;

            var contactExpireDays = await _settingManager.GetOrNullForCurrentTenantAsync(CustomerSettingNames.ContactExpireDays);
            confing.ContactExpireDays = int.TryParse(contactExpireDays, out var _contactExpireDays) ? _contactExpireDays : 0;

            var enabled = await _settingManager.GetOrNullForCurrentTenantAsync(CustomerSettingNames.Enabled);
            confing.Enabled = bool.TryParse(enabled, out var _enabled) && _enabled;
            return confing;
        }

        public async Task<bool> SetCustomerAsync(CustomerSettings input)
        {
            await _settingManager.SetForCurrentTenantAsync(CustomerSettingNames.NotifyEnabled, input.NotifyEnabled.ToString().ToLower());
            await _settingManager.SetForCurrentTenantAsync(CustomerSettingNames.NotifyDays, input.NotifyDays.ToString());
            await _settingManager.SetForCurrentTenantAsync(CustomerSettingNames.NumberOfCustomers, input.NumberOfCustomers.ToString());
            await _settingManager.SetForCurrentTenantAsync(CustomerSettingNames.DealExpireDays, input.DealExpireDays.ToString());
            await _settingManager.SetForCurrentTenantAsync(CustomerSettingNames.ContactExpireDays, input.ContactExpireDays.ToString());
            await _settingManager.SetForCurrentTenantAsync(CustomerSettingNames.Enabled, input.Enabled.ToString());
            return true;
        }

        #endregion
    }
}
