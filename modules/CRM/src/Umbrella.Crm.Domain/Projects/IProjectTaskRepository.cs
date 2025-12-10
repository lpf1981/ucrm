using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 项目关联任务的仓储
    /// </summary>
    public interface IProjectTaskRepository : IRepository<ProjectTask, Guid>
    {
        Task<CrmPagedResult<ProjectTask>> GetPagedListAsync(string keyword, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }
}
