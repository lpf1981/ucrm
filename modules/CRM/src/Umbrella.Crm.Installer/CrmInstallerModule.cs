using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Umbrella.Crm;

[DependsOn(
    typeof(AbpVirtualFileSystemModule)
    )]
public class CrmInstallerModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<CrmInstallerModule>();
        });
    }
}
