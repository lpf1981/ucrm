using Umbrella.Crm.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Umbrella.Crm;

public abstract class CrmController : AbpControllerBase
{
    protected CrmController()
    {
        LocalizationResource = typeof(CrmResource);
    }
}
