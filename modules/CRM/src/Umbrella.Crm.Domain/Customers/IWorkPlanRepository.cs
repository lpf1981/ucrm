using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 工作机会仓储
    /// </summary>
    public interface IWorkPlanRepository : IRepository<WorkPlan, Guid>
    {
        Task<CrmPagedResult<WorkPlan>> GetPagedListAsync(string keyword, Guid? userId, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
