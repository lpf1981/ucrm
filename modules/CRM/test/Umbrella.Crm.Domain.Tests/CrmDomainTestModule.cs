using Volo.Abp.Modularity;

namespace Umbrella.Crm;

[DependsOn(
    typeof(CrmDomainModule),
    typeof(CrmTestBaseModule)
)]
public class CrmDomainTestModule : AbpModule
{

}
