using Umbrella.Crm.Localization;
using Volo.Abp.Localization;
using Volo.Abp.Settings;

namespace Umbrella.Crm.Settings
{
    public class CrmSettingDefinitionProvider : SettingDefinitionProvider
    {
        public override void Define(ISettingDefinitionContext context)
        {
            // 天数 
            context.Add(new SettingDefinition(CrmSettingNames.NotifyDays, "1", L("NotifyDays")));

            // 通知项 
            context.Add(new SettingDefinition(CrmSettingNames.NotifyEnabled, "false",L("NotifyEnabled")));

            context.Add(new SettingDefinition(CrmSettingNames.NumberOfCustomers,"1", L("NumberOfCustomers")));
            context.Add(new SettingDefinition(CrmSettingNames.ContactExpireDays, "1", L("ContactExpireDays")));
            context.Add(new SettingDefinition(CrmSettingNames.DealExpireDays, "1", L("DealExpireDays")));
            context.Add(new SettingDefinition(CrmSettingNames.Enabled, "true", L("Enabled")));

        }

        private static LocalizableString L(string name)
        {
            return new LocalizableString(typeof(CrmResource), name);
        }
    }
}
