using Volo.Abp.Modularity;

namespace Umbrella;

[DependsOn(
    typeof(UmbrellaApplicationModule),
    typeof(UmbrellaDomainTestModule)
)]
public class UmbrellaApplicationTestModule : AbpModule
{

}
