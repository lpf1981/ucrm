
using Umbrella.Crm.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Umbrella.Crm.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(CrmEntityFrameworkCoreModule),
    typeof(CrmApplicationContractsModule)
)]
public class UmbrellaDbMigratorModule : AbpModule
{
}
