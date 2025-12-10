using Volo.Abp.AutoMapper;
using Volo.Abp.Modularity;

namespace Umbrella.Cache
{
    [DependsOn()]
    public class UmbrellaCacheModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            ConfigureLocalization();
            Configure<AbpAutoMapperOptions>(options =>
            {
                options.AddMaps<UmbrellaCacheModule>();
            });
        }

        private void ConfigureLocalization()
        {

        }
    }
}
