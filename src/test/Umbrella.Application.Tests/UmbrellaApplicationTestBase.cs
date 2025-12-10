using Volo.Abp.Modularity;

namespace Umbrella;

public abstract class UmbrellaApplicationTestBase<TStartupModule> : UmbrellaTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
