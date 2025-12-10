using Umbrella.Crm.Localization;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm;


[RemoteService(IsEnabled = false)]
public abstract class UmbrellaCrmAppService : ApplicationService
{
    protected UmbrellaCrmAppService()
    {
    }
}
