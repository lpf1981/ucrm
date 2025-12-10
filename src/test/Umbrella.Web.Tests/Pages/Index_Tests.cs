using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Umbrella.Pages;

[Collection(UmbrellaTestConsts.CollectionDefinitionName)]
public class Index_Tests : UmbrellaWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
