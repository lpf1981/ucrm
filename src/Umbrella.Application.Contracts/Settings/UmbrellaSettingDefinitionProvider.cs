using Volo.Abp.Settings;

namespace Umbrella.Settings;

public class UmbrellaSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(UmbrellaSettings.MySetting1));
    }
}
