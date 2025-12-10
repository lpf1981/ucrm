using Volo.Abp.Modularity;

namespace Umbrella.Crm;

[DependsOn(
    typeof(CrmApplicationModule),
    typeof(CrmDomainTestModule)
    )]
public class CrmApplicationTestModule : AbpModule
{

}
