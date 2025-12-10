using Umbrella.Samples;
using Xunit;

namespace Umbrella.EntityFrameworkCore.Domains;

[Collection(UmbrellaTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<UmbrellaEntityFrameworkCoreTestModule>
{

}
