using Umbrella.Samples;
using Xunit;

namespace Umbrella.EntityFrameworkCore.Applications;

[Collection(UmbrellaTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<UmbrellaEntityFrameworkCoreTestModule>
{

}
