using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace Umbrella.Crm;

[DependsOn(
    typeof(CrmDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class CrmApplicationContractsModule : AbpModule
{

}
