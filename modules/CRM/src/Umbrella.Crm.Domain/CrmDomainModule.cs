using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Umbrella.Crm;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(CrmDomainSharedModule)
)]
public class CrmDomainModule : AbpModule
{

}
