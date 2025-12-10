using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Projects
{
    /// <summary>
    /// 项目关联项的仓储
    /// </summary>
    public interface IProjectItemsRepository : IRepository<ProjectItems, Guid>
    {
        Task<CrmPagedResult<ProjectItems>> GetPagedListAsync(string keyword, Guid? projectId,  int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);
    }

}
