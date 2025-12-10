using Volo.Abp.Modularity;

namespace Umbrella;

/* Inherit from this class for your domain layer tests. */
public abstract class UmbrellaDomainTestBase<TStartupModule> : UmbrellaTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
