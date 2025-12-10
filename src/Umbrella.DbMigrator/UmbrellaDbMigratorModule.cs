using Umbrella.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Umbrella.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(UmbrellaEntityFrameworkCoreModule),
    typeof(UmbrellaApplicationContractsModule)
)]
public class UmbrellaDbMigratorModule : AbpModule
{
}
