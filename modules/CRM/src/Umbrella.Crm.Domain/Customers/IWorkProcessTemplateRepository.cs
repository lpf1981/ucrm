using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 工作流程模版仓储
    /// </summary>
    public interface IWorkProcessTemplateRepository : IRepository<WorkProcessTemplate, Guid>
    {
        Task<CrmPagedResult<WorkProcessTemplate>> GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
