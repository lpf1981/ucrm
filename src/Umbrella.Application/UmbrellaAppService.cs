using Umbrella.Localization;
using Volo.Abp.Application.Services;

namespace Umbrella;

/* Inherit your application services from this class.
 */
public abstract class UmbrellaAppService : ApplicationService
{
    protected UmbrellaAppService()
    {
        LocalizationResource = typeof(UmbrellaResource);
    }
}
