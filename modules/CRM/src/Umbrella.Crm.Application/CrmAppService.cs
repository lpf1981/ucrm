using Umbrella.Crm.Localization;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm;

public abstract class CrmAppService : ApplicationService
{
    protected CrmAppService()
    {
        LocalizationResource = typeof(CrmResource);
        ObjectMapperContext = typeof(CrmApplicationModule);
    }
}
