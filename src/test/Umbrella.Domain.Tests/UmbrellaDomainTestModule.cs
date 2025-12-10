using Volo.Abp.Modularity;

namespace Umbrella;

[DependsOn(
    typeof(UmbrellaDomainModule),
    typeof(UmbrellaTestBaseModule)
)]
public class UmbrellaDomainTestModule : AbpModule
{

}
