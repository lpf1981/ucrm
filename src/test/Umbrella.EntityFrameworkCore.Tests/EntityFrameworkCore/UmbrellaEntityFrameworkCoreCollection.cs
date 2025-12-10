using Xunit;

namespace Umbrella.EntityFrameworkCore;

[CollectionDefinition(UmbrellaTestConsts.CollectionDefinitionName)]
public class UmbrellaEntityFrameworkCoreCollection : ICollectionFixture<UmbrellaEntityFrameworkCoreFixture>
{

}
