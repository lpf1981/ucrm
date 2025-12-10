using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace Umbrella;

[Dependency(ReplaceServices = true)]
public class UmbrellaBrandingProvider : DefaultBrandingProvider
{
    public override string AppName => "Umbrella";
}
