using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 开发计划仓储
    /// </summary>
    public interface IDevelopmentPlanRepository : IRepository<DevelopmentPlan, Guid>
    {
        Task<CrmPagedResult<DevelopmentPlan>> GetPagedListAsync(string keyword, Guid? userId, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
