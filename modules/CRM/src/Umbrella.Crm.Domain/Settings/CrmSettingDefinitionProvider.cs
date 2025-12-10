using Umbrella.Crm.Localization;
using Umbrella.Crm.Settings;
using Volo.Abp.Localization;
using Volo.Abp.Settings;

namespace Umbrella.Crm.Configurations
{
    public class CrmSettingDefinitionProvider : SettingDefinitionProvider
    {
        public override void Define(ISettingDefinitionContext context)
        {
            // 天数 
            context.Add(new SettingDefinition(CustomerSettingNames.NotifyDays, "1", L("NotifyDays")));

            // 通知项 
            context.Add(new SettingDefinition(CustomerSettingNames.NotifyEnabled, "false",L("NotifyEnabled")));

            context.Add(new SettingDefinition(CustomerSettingNames.NumberOfCustomers,"1", L("NumberOfCustomers")));
            context.Add(new SettingDefinition(CustomerSettingNames.ContactExpireDays, "1", L("ContactExpireDays")));
            context.Add(new SettingDefinition(CustomerSettingNames.DealExpireDays, "1", L("DealExpireDays")));
            context.Add(new SettingDefinition(CustomerSettingNames.Enabled, "true", L("Enabled")));

            context.Add(new SettingDefinition(ContractSettingNames.NotifyEnabled, "true", L("Enabled")));
            context.Add(new SettingDefinition(ContractSettingNames.NotifyDays, "true", L("Enabled")));

        }

        private static LocalizableString L(string name)
        {
            return new LocalizableString(typeof(CrmResource), name);
        }
    }
}
