using Umbrella.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Umbrella.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class UmbrellaController : AbpControllerBase
{
    protected UmbrellaController()
    {
        LocalizationResource = typeof(UmbrellaResource);
    }
}
